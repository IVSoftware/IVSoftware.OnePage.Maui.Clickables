# One deployment/launch attempt on the established S10e. No app-data deletion or input gestures.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidatePattern('^[A-Fa-f0-9]{64}$')][string]$ExpectedApkSha256,
    [ValidateRange(1,5)][int]$Attempt = 1
)
$ErrorActionPreference = 'Stop'
$taskAdb = 'C:/Program Files (x86)/Android/android-sdk/platform-tools/adb.exe'
$taskSerial = 'R38MA0BKBEJ'
$taskPackage = 'com.ivsoftware.onepage.maui.opclickablestack.demo'
$taskSharedVerification = 'D:/Codex/IVSoftware/Quatch/Dalikt/verification'
$taskArtifacts = Join-Path $PSScriptRoot 'artifacts'
[void][IO.Directory]::CreateDirectory($taskArtifacts)
. (Join-Path $taskSharedVerification 'android-cellular-boundary.ps1')
. (Join-Path $taskSharedVerification 'android-startup.ps1')

function Read-DemoAdb {
    param([string[]]$Arguments, [string]$BinaryPath, [int]$TimeoutMilliseconds = 10000)
    $taskProcess = [Diagnostics.Process]::new()
    $taskProcess.StartInfo.FileName = $taskAdb
    $taskProcess.StartInfo.UseShellExecute = $false
    $taskProcess.StartInfo.CreateNoWindow = $true
    $taskProcess.StartInfo.RedirectStandardOutput = $true
    $taskProcess.StartInfo.RedirectStandardError = $true
    foreach ($taskArgument in @('-s', $taskSerial) + $Arguments) { [void]$taskProcess.StartInfo.ArgumentList.Add($taskArgument) }
    $taskFile = $null
    try {
        if (-not $taskProcess.Start()) { throw 'Demo device operation could not start.' }
        if ($BinaryPath) {
            $taskFile = [IO.File]::Create($BinaryPath)
            $taskOutput = $taskProcess.StandardOutput.BaseStream.CopyToAsync($taskFile)
        } else { $taskOutput = $taskProcess.StandardOutput.ReadToEndAsync() }
        $taskErrors = $taskProcess.StandardError.ReadToEndAsync()
        if (-not $taskProcess.WaitForExit($TimeoutMilliseconds)) {
            $taskProcess.Kill()
            throw 'Demo device operation timed out; return to Gabriel.'
        }
        if ($taskProcess.ExitCode -ne 0) { throw ('Demo device operation failed: ' + $taskErrors.GetAwaiter().GetResult()) }
        if ($BinaryPath) { [void]$taskOutput.GetAwaiter().GetResult() }
        else { $taskOutput.GetAwaiter().GetResult() }
    } finally {
        if ($taskFile) { $taskFile.Dispose() }
        $taskProcess.Dispose()
    }
}

function Assert-DemoSafety {
    if ((Read-DemoAdb @('get-state')).Trim() -cne 'device') { throw 'Established S10e unavailable.' }
    $taskCellular = Read-AndroidCellularEvidence -Read { param([string[]]$Arguments) Read-DemoAdb $Arguments }
    $taskReasons = @(Get-AndroidCellularRejections $taskCellular)
    $taskWifi = (Read-DemoAdb @('shell','settings','get','global','wifi_on')).Trim() -ceq '0' -and
        (Read-DemoAdb @('shell','cmd','wifi','status')) -match '(?im)^\s*Wifi is disabled\s*$'
    $taskBluetoothText = Read-DemoAdb @('shell','dumpsys','bluetooth_manager')
    $taskBluetooth = (Read-DemoAdb @('shell','settings','get','global','bluetooth_on')).Trim() -ceq '0' -and
        $taskBluetoothText -match '(?im)^\s*enabled:\s*false\s*$' -and $taskBluetoothText -match '(?im)^\s*state:\s*OFF\s*$'
    $taskLock = Read-DemoAdb @('shell','dumpsys','window','policy')
    $taskUnlocked = $taskLock -match '(?im)\b(showing|mShowingLockscreen)=false\b' -and
        $taskLock -notmatch '(?im)\b(showing|mShowingLockscreen)=true\b'
    if (-not $taskWifi -or -not $taskBluetooth -or -not $taskUnlocked -or $taskReasons.Count) {
        throw ('S10e must be unlocked with Wi-Fi, Bluetooth, and all mobile data off. ' + ($taskReasons -join '; '))
    }
    [pscustomobject]@{ ObservedUtc = [DateTime]::UtcNow; Serial = $taskSerial; WifiOff = $taskWifi; BluetoothOff = $taskBluetooth; MobileDataOff = ($taskReasons.Count -eq 0); Unlocked = $taskUnlocked }
}

$taskParity = & (Join-Path $PSScriptRoot 'assert-resources.ps1')
$taskApk = $taskParity.Apk
$taskHash = (Get-FileHash -LiteralPath $taskApk -Algorithm SHA256).Hash
if ($taskHash -cne $ExpectedApkSha256.ToUpperInvariant()) { throw 'APK differs from the successful build; do not deploy.' }
$taskBadging = & 'C:/Program Files (x86)/Android/android-sdk/build-tools/36.0.0/aapt2.exe' dump badging $taskApk
if ($LASTEXITCODE -ne 0 -or ($taskBadging -join "`n") -notmatch "package: name='$([regex]::Escape($taskPackage))'") { throw 'APK identity mismatch.' }
$taskActivity = @($taskBadging | Select-String "^launchable-activity: name='([^']+)'")
if ($taskActivity.Count -ne 1) { throw 'Launch activity unavailable.' }
$taskComponent = $taskPackage + '/' + $taskActivity[0].Matches[0].Groups[1].Value
$taskSafety = Assert-DemoSafety
$taskInstall = Read-DemoAdb -Arguments @('install','--no-incremental','-r',$taskApk) -TimeoutMilliseconds 60000
if ($taskInstall -notmatch '(?m)^Success\s*$') { throw 'Deployment unconfirmed; do not launch.' }
$taskInstalled = (Read-DemoAdb @('shell','pm','path',$taskPackage)).Trim()
if ($taskInstalled -cnotmatch '^package:(/data/app/[A-Za-z0-9_./+~=-]+/base\.apk)$') { throw 'Installed APK path unverified; do not launch.' }
$taskInstalledHash = Read-DemoAdb @('shell','sha256sum',$Matches[1])
if ($taskInstalledHash -notmatch ('(?im)^' + [regex]::Escape($taskHash) + '\s')) { throw 'Installed APK differs from successful build; do not launch.' }
$taskSafety = Assert-DemoSafety
$taskReady = {
    param($expectedPid)
    $taskDump = Read-StartupCommand @('shell','uiautomator','dump','/data/local/tmp/opclickablestack-startup.xml')
    if ($taskDump.TimedOut) { return $false }
    if ($taskDump.ExitCode -ne 0) { throw 'Startup UI inspection failed.' }
    $taskUi = Read-StartupCommand @('exec-out','cat','/data/local/tmp/opclickablestack-startup.xml')
    if ($taskUi.TimedOut) { return $false }
    if ($taskUi.ExitCode -ne 0) { throw 'Startup UI dump unavailable.' }
    [IO.File]::WriteAllText((Join-Path $taskArtifacts 'startup-ui.xml'), $taskUi.Output)
    return $taskUi.Output.Contains('Click a command') -and $taskUi.Output.Contains($taskPackage)
}
$taskLaunchUtc = [DateTime]::UtcNow
$taskStarted = Start-AndroidAppBounded -AdbPath $taskAdb -Serial $taskSerial -Package $taskPackage -Component $taskComponent -Readiness $taskReady
if (-not $taskStarted.Succeeded) { throw $taskStarted.Detail }
$taskSafety = Assert-DemoSafety
$taskWindows = Read-DemoAdb @('shell','dumpsys','window','displays')
if ($taskWindows -notmatch ('mCurrentFocus=.*' + [regex]::Escape($taskPackage) + '/')) { throw 'Demo lost foreground; no capture or further input.' }
Read-DemoAdb -Arguments @('exec-out','screencap','-p') -BinaryPath (Join-Path $taskArtifacts 'startup.png')
$taskEvidence = [ordered]@{
    Machine = $env:COMPUTERNAME; Package = $taskPackage; Component = $taskComponent
    LaunchUtc = $taskLaunchUtc; VerifiedUtc = [DateTime]::UtcNow; Startup = $taskStarted
    ApkSha256 = $taskHash; Resources = $taskParity; Safety = $taskSafety
    DataPreserved = $true; RtsAttempt = $Attempt
}
$taskEvidence | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $taskArtifacts 'startup.json')
$taskEvidence | ConvertTo-Json -Depth 5
