# OnePage namespace build verification

The MAUI Clickables solution and its four source libraries use package-based CLR
namespaces: plural `Clickables`, singular `Mappable`, singular individual types.
Existing functional subnamespaces remain under their owning package namespace.
This is a source-breaking namespace change; consumers outside the selected
solution must update their imports when adopting these revisions.

Both MAUI assemblies register the exact shared URI:

```xml
xmlns:op="http://schemas.ivsoftware.com/2026/onepage/maui/"
```

Each MAUI library registers its own namespaces and its portable peer's namespaces
using `XmlnsDefinition.AssemblyName`. The portable libraries do not reference MAUI.

`SchemaProbe.xaml` resolves native controls, a MAUI interop type, portable peers,
and a portable identity enum through this single URI. The probe is a compile-only
resource dictionary; it is not part of either demo and is never launched.

Run from the MAUI Clickables repository root. Restore offline from previously
verified installed packages, then build with warnings visible, assembly signing
and package generation disabled for this Debug verification:

```powershell
dotnet restore .\IVSoftware.OnePage.Maui.Clickables.sln --configfile .\verification\namespace-policy\NuGet.Offline.Config -p:SignAssembly=false -p:GeneratePackageOnBuild=false -p:NuGetAudit=false -m:1 -nr:false
dotnet build .\IVSoftware.OnePage.Maui.Clickables.sln --no-restore -c Debug -p:TargetFrameworks=net10.0-windows10.0.19041.0 -p:SignAssembly=false -p:GeneratePackageOnBuild=false -p:TreatWarningsAsErrors=false -p:WarningsAsErrors= -m:1 -nr:false
dotnet restore .\verification\namespace-policy\NamespaceProbe.csproj --configfile .\verification\namespace-policy\NuGet.Offline.Config -p:SignAssembly=false -p:GeneratePackageOnBuild=false -p:NuGetAudit=false -m:1 -nr:false
dotnet build .\verification\namespace-policy\NamespaceProbe.csproj --no-restore -c Debug -p:SignAssembly=false -p:GeneratePackageOnBuild=false -p:TreatWarningsAsErrors=false -p:WarningsAsErrors= -m:1 -nr:false
```

Package provenance preflight on ASTRALIS verified 164 installed NuGet package
content hashes against their nuget.org source metadata and existing restore
records under `C:\Users\tgreg\.nuget\packages`. No packages were downloaded.

The requested stopping point is BOK. Windows compilation does not establish
Android/iOS compilation, runtime behavior, package correctness, or publication.