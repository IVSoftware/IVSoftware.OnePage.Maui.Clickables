> [!WARNING]
> ```text
>             VERSION 1.0.0 — BETA
>        MORE BETA VERSIONS ARE COMING
>
> ALL METHODS AND PROPERTIES IN THIS PACKAGE --
>        EVEN THOSE BASED ON REAL CODE --
>           ARE ENTIRELY FICTIONAL.
>
>    REFERENCES TO PUBLISHED NUGET BUNDLES
>        IN THE REAL IVS ECOSYSTEM ARE
>            IMPERSONATED...POORLY.
>
>       THE FOLLOWING CODEBASE CONTAINS
>  COARSE WORKING ASSUMPTIONS AND DUE TO ITS BETA
>       NATURE IT SHOULD NOT BE ADOPTED
>                  BY ANYONE.
> ```

# IVSoftware.OnePage.Maui.Clickables

.NET MAUI class library for OnePage clickable controls.

## NuGet package

Package ID: IVSoftware.OnePage.Maui.Clickables

Version: 1.0.0-beta.0

This initial beta establishes the package scaffold. Component implementations and a stable public API are pending.

Build and generate the package from a Visual Studio Developer Command Prompt:

    msbuild IVSoftware.OnePage.Maui.Clickables.sln -restore -p:Configuration=Release

The package is generated in IVSoftware.OnePage.Maui.Clickables/bin/Release/. Builds use the shared IVSoftware assembly signing configuration from the SQLiteMarkdown project.

## Demo

The root solution contains the library and its sibling `IVSoftware.OnePage.Maui.Clickables.Demo` application.
Open `IVSoftware.OnePage.Maui.Clickables.sln` in Visual Studio and select
`IVSoftware.OnePage.Maui.Clickables.Demo` as the startup project.

The demo is a branded starter shell matching the Deck demos. Component implementations
and interactive examples are pending.

To launch on Windows without assembly signing or NuGet package generation:

    dotnet run --project IVSoftware.OnePage.Maui.Clickables.Demo -f net10.0-windows10.0.19041.0 -p:SignAssembly=false -p:GeneratePackageOnBuild=false
