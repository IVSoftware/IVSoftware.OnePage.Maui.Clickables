[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Project,
    [string]$TargetPattern = '^net10\.0-android|^\.NETStandard'
)
$ErrorActionPreference = 'Stop'
Add-Type -Path 'C:\Program Files\dotnet\sdk\10.0.100\NuGet.Packaging.dll'
$pending = [Collections.Generic.Stack[string]]::new()
$pending.Push([IO.Path]::GetFullPath($Project))
$projects = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
$packages = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
while ($pending.Count) {
    $projectPath = $pending.Pop()
    if (-not $projects.Add($projectPath)) { continue }
    $projectDirectory = Split-Path $projectPath -Parent
    [xml]$projectXml = Get-Content -Raw -LiteralPath $projectPath
    foreach ($reference in $projectXml.SelectNodes('//ProjectReference')) {
        $pending.Push([IO.Path]::GetFullPath((Join-Path $projectDirectory $reference.Include)))
    }
    $assetPath = Join-Path $projectDirectory 'obj\project.assets.json'
    $assets = Get-Content -Raw -LiteralPath $assetPath | ConvertFrom-Json
    $packageNames = @($assets.targets.PSObject.Properties | Where-Object {
        $_.Name -match $TargetPattern
    } | ForEach-Object { $_.Value.PSObject.Properties | Where-Object { $_.Value.type -eq 'package' } | ForEach-Object Name } | Sort-Object -Unique)
    foreach ($packageName in $packageNames) {
        if (-not $packages.Add($packageName)) { continue }
        $library = $assets.libraries.$packageName
        $packagePath = $null
        foreach ($folder in $assets.packageFolders.PSObject.Properties.Name) {
            $candidate = Join-Path $folder $library.path
            if (Test-Path -LiteralPath $candidate) { $packagePath = $candidate; break }
        }
        if (-not $packagePath) { throw "Installed package missing: $packageName" }
        $metadata = Get-Content -Raw -LiteralPath (Join-Path $packagePath '.nupkg.metadata') | ConvertFrom-Json
        if ($metadata.source -ne 'https://api.nuget.org/v3/index.json') {
            throw "Noncanonical package source: $packageName at $packagePath"
        }
        $archive = Get-ChildItem -LiteralPath $packagePath -Filter '*.nupkg' | Select-Object -First 1
        if (-not $archive) { throw "Package archive missing: $packageName at $packagePath" }
        $stream = [IO.File]::OpenRead($archive.FullName)
        $reader = [NuGet.Packaging.PackageArchiveReader]::new($stream)
        try { $contentHash = $reader.GetContentHash([Threading.CancellationToken]::None, $null) }
        finally { $reader.Dispose(); $stream.Dispose() }
        $archiveHash = [Convert]::ToBase64String([Convert]::FromHexString((Get-FileHash -LiteralPath $archive.FullName -Algorithm SHA512).Hash))
        $storedArchiveHash = (Get-Content -Raw -LiteralPath ($archive.FullName + '.sha512')).Trim()
        if ($contentHash -ne ($library.sha512 -replace '^sha512-', '') -or
            $contentHash -ne $metadata.contentHash -or $archiveHash -ne $storedArchiveHash) {
            throw "Package content-hash conflict: $packageName at $packagePath"
        }
    }
}
"Verified $($packages.Count) installed nuget.org package archives across $($projects.Count) project graphs on $env:COMPUTERNAME."
