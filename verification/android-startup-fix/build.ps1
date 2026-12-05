# Regenerate Android outputs without restoring dependencies or changing project policy.
# One build attempt; a failure returns control without deployment or automatic retries.
$ErrorActionPreference = 'Stop'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$taskRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$taskProject = Join-Path $taskRoot 'IVSoftware.OnePage.Maui.OPClickableStack.Demo/IVSoftware.OnePage.Maui.OPClickableStack.Demo.csproj'
$taskKey = Join-Path $env:USERPROFILE 'AppData/Local/Xamarin/Mono for Android/debug.keystore'
if (-not (Test-Path -LiteralPath $taskKey -PathType Leaf)) { throw 'Existing external Android Debug key is missing.' }
& dotnet build $taskProject -t:Rebuild -f net10.0-android -c Debug --no-restore -m:1 -nr:false `
    /p:SignAssembly=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors= `
    /p:EmbedAssembliesIntoApk=true "/p:_ApkDebugKeyStore=$taskKey" --verbosity minimal
if ($LASTEXITCODE -ne 0) { throw "Android build failed ($LASTEXITCODE); do not deploy." }
& (Join-Path $PSScriptRoot 'assert-resources.ps1')
