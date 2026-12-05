# Repair sandbox Debug signing with the established external key; never copy or modify the key.
[CmdletBinding()]
param([Parameter(Mandatory)][ValidatePattern('^[A-Fa-f0-9]{64}$')][string]$ExpectedApkSha256)
$ErrorActionPreference = 'Stop'
$taskAdb = 'C:/Program Files (x86)/Android/android-sdk/platform-tools/adb.exe'
$taskJava = 'C:/Program Files/Android/openjdk/jdk-21.0.8/bin/java.exe'
$taskKeytool = 'C:/Program Files/Android/openjdk/jdk-21.0.8/bin/keytool.exe'
$taskSigner = 'C:/Program Files (x86)/Android/android-sdk/build-tools/36.0.0/lib/apksigner.jar'
$taskKey = Join-Path $env:USERPROFILE 'AppData/Local/Xamarin/Mono for Android/debug.keystore'
$taskArtifacts = Join-Path $PSScriptRoot 'artifacts'
[void][IO.Directory]::CreateDirectory($taskArtifacts)
. 'D:/Codex/IVSoftware/Quatch/Dalikt/verification/android-startup.ps1'
function Read-SigningDevice([string[]]$Arguments) {
    $taskResult = Invoke-AndroidStartupCommand -AdbPath $taskAdb -Serial 'R38MA0BKBEJ' -Arguments $Arguments -TimeoutMilliseconds 10000
    if ($taskResult.TimedOut -or $taskResult.ExitCode -ne 0) { throw 'Signing evidence unavailable; no signing or installation.' }
    $taskResult.Output
}
$taskParity = & (Join-Path $PSScriptRoot 'assert-resources.ps1')
$taskApk = $taskParity.Apk
if ((Get-FileHash -LiteralPath $taskApk -Algorithm SHA256).Hash -cne $ExpectedApkSha256.ToUpperInvariant()) { throw 'BOK APK changed; no signing.' }
$taskPaths = (Read-SigningDevice @('shell','pm','path','com.ivsoftware.onepage.maui.opclickablestack.demo')).Trim()
if ($taskPaths -cnotmatch '^package:(/data/app/[A-Za-z0-9_./+~=-]+/base\.apk)$') { throw 'Installed demo APK path is unverified.' }
$taskInstalled = Join-Path $taskArtifacts 'installed-before.apk'
[void](Read-SigningDevice @('pull',$Matches[1],$taskInstalled))
$taskCertificate = & $taskJava -jar $taskSigner verify --print-certs $taskInstalled 2>&1
if ($LASTEXITCODE -ne 0) { throw 'Installed APK certificate verification failed.' }
$taskInstalledDigest = @($taskCertificate | Where-Object { $_ -match '^Signer #1 certificate SHA-256 digest:' })
if ($taskInstalledDigest.Count -ne 1) { throw 'Installed certificate is ambiguous.' }
$taskInstalledDigest = ($taskInstalledDigest[0] -replace '^.*digest:\s*','').Trim().ToUpperInvariant()
$taskKeyCertificate = & $taskKeytool -list -v -alias androiddebugkey -keystore $taskKey -storepass android 2>&1
if ($LASTEXITCODE -ne 0) { throw 'Existing Debug certificate is unavailable.' }
$taskKeyDigest = @($taskKeyCertificate | Where-Object { $_ -match '^\s*SHA256:' })
if ($taskKeyDigest.Count -ne 1) { throw 'Existing Debug certificate is ambiguous.' }
$taskKeyDigest = ($taskKeyDigest[0] -replace '^\s*SHA256:\s*','' -replace ':','').Trim().ToUpperInvariant()
if ($taskInstalledDigest -cne $taskKeyDigest) { throw 'Existing Debug key does not match installed demo; no signing or installation.' }
$taskAligned = Join-Path $taskArtifacts 'aligned-debug.apk'
& $taskJava -jar $taskSigner sign --ks $taskKey --ks-key-alias androiddebugkey --ks-pass pass:android --key-pass pass:android --out $taskAligned $taskApk
if ($LASTEXITCODE -ne 0) { throw 'Debug signing failed; deployment remains blocked.' }
& $taskJava -jar $taskSigner verify $taskAligned
if ($LASTEXITCODE -ne 0) { throw 'Aligned APK verification failed; deployment remains blocked.' }
Copy-Item -LiteralPath $taskApk -Destination (Join-Path $taskArtifacts 'sandbox-key.apk')
Copy-Item -LiteralPath $taskAligned -Destination $taskApk
$taskEvidence = [ordered]@{
    ApkSha256 = (Get-FileHash -LiteralPath $taskApk -Algorithm SHA256).Hash
    SigningCertificateSha256 = $taskKeyDigest; KeyPath = $taskKey
    InstalledCertificateMatched = $true; Resources = $taskParity
}
$taskEvidence | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $taskArtifacts 'signing.json')
$taskEvidence | ConvertTo-Json
