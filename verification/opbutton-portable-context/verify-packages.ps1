$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$taskPackageRoot = 'C:\Users\tgreg\.nuget\packages'
$taskPackages = @(
    'ivsoftware.glyphprovider.portable/1.2.0-rc',
    'ivsoftware.portable.common/1.1.2',
    'ivsoftware.portable.disposable/2.0.0',
    'ivsoftware.portable.disposable.authorityepochprovider/1.0.3',
    'ivsoftware.portable.sqlitemarkdown/1.0.2-rc',
    'ivsoftware.portable.threading/2.0.0',
    'ivsoftware.portable.watchdogtimer/2.0.0-rc',
    'ivsoftware.portable.xml.linq.xboundobject/2.1.1-beta'
)
Add-Type -Path 'C:\Program Files\dotnet\sdk\10.0.100\NuGet.Common.dll',
    'C:\Program Files\dotnet\sdk\10.0.100\NuGet.Versioning.dll',
    'C:\Program Files\dotnet\sdk\10.0.100\NuGet.Packaging.dll'
$taskAssets = Get-Content -LiteralPath (Join-Path $taskRoot 'IVSoftware.OnePage.Maui.OPButton.Demo\obj\project.assets.json') -Raw | ConvertFrom-Json
foreach ($taskPackage in $taskPackages) {
    $taskPath = Join-Path $taskPackageRoot $taskPackage
    $taskParts = $taskPackage.Split('/')
    $taskArchive = Join-Path $taskPath ($taskParts[0] + '.' + $taskParts[1] + '.nupkg')
    $taskMetadata = Get-Content -LiteralPath (Join-Path $taskPath '.nupkg.metadata') -Raw | ConvertFrom-Json
    $taskHash = (Get-Content -LiteralPath ($taskArchive + '.sha512') -Raw).Trim()
    $taskActual = [Convert]::ToBase64String([Security.Cryptography.SHA512]::HashData([IO.File]::ReadAllBytes($taskArchive)))
    # Signed-package content hashes exclude the signature; archive hashes include it.
    $taskReader = [NuGet.Packaging.PackageArchiveReader]::new($taskArchive)
    try { $taskContentHash = $taskReader.GetContentHash([Threading.CancellationToken]::None, $null) }
    finally { $taskReader.Dispose() }
    $taskLibrary = $taskAssets.libraries.PSObject.Properties | Where-Object { $_.Name -ieq $taskPackage }
    if ($taskMetadata.source -ne 'https://api.nuget.org/v3/index.json' -or
        $taskHash -ne $taskActual -or $taskContentHash -ne $taskMetadata.contentHash -or
        $taskContentHash -ne $taskLibrary.Value.sha512) {
        throw "Package provenance or hash mismatch remains: $taskPath"
    }
    Write-Output "$env:COMPUTERNAME verified canonical source and SHA512: $taskPath"
}
