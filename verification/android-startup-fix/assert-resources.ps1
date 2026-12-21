# Compare compiled managed IDs with the signed APK, before any device deployment.
[CmdletBinding()]
param([string]$ResourceDumpPath)
$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$taskProject = Join-Path $taskRoot 'IVSoftware.OnePage.Maui.OPClickableStack.Demo'
$taskApk = Join-Path $taskProject 'bin/Debug/net10.0-android/com.ivsoftware.onepage.maui.opclickablestack.demo-Signed.apk'
$taskDesigner = Join-Path $taskProject 'obj/Debug/net10.0-android/_Microsoft.Android.Resource.Designer.dll'
if ($ResourceDumpPath) {
    $taskDump = Get-Content -LiteralPath $ResourceDumpPath
} else {
    $taskDump = & 'C:/Program Files (x86)/Android/android-sdk/build-tools/36.0.0/aapt2.exe' dump resources $taskApk
    if ($LASTEXITCODE -ne 0) { throw 'APK resource inspection failed; do not deploy.' }
}
$taskIds = @{}
foreach ($taskLine in $taskDump) {
    if ($taskLine -match '^\s*resource (0x[0-9a-f]+) (attr|style|id)/(\S+)\s*$') {
        $taskIds[$Matches[2] + '/' + $Matches[3].Replace('.', '_')] = $Matches[1]
    }
}
$taskAssembly = [Reflection.Assembly]::LoadFile($taskDesigner)
$taskTypeMap = @{ Attribute = 'attr'; Style = 'style'; Id = 'id' }
$taskChecked = 0
$taskMismatches = @()
foreach ($taskType in $taskAssembly.GetTypes()) {
    if (-not $taskTypeMap.ContainsKey($taskType.Name)) { continue }
    foreach ($taskField in $taskType.GetFields()) {
        if (-not $taskField.IsLiteral) { continue }
        $taskKey = $taskTypeMap[$taskType.Name] + '/' + $taskField.Name
        $taskExpected = '0x{0:x8}' -f $taskField.GetRawConstantValue()
        if ($taskIds[$taskKey] -cne $taskExpected) {
            $taskMismatches += "$taskKey managed=$taskExpected apk=$($taskIds[$taskKey])"
        }
        $taskChecked++
    }
}
if ($taskChecked -lt 1000) { throw 'Insufficient compiled resource evidence; do not deploy.' }
if ($taskMismatches.Count) {
    throw ("Android resource IDs disagree ($($taskMismatches.Count)/$taskChecked); do not deploy. " + (($taskMismatches | Select-Object -First 8) -join '; '))
}
[pscustomobject]@{ Checked = $taskChecked; Mismatches = 0; Apk = $taskApk }
