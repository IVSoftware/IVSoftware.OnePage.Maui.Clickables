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

The published beta establishes the package scaffold. The current source includes the canonical MAUI `OPButton` backed by `OPButtonImpl` from Portable Clickables.

Build and generate the package from a Visual Studio Developer Command Prompt:

    msbuild IVSoftware.OnePage.Maui.Clickables.sln -restore -p:Configuration=Release

The package is generated in IVSoftware.OnePage.Maui.Clickables/bin/Release/. Builds use the shared IVSoftware assembly signing configuration from the SQLiteMarkdown project.

## Demo

`IVSoftware.OnePage.Maui.OPButton.Demo` is the workshop for the canonical OPButton.
Its `LateralButton` specializes the library control and uses the library's portable button peer.

Keep the MAUI Mappable, Portable Clickables, and Portable Mappable repositories
beside this repository to resolve the source project references.

Run the workshop on Windows:

    dotnet run --project IVSoftware.OnePage.Maui.OPButton.Demo -f net10.0-windows10.0.19041.0 -p:SignAssembly=false -p:GeneratePackageOnBuild=false

`IVSoftware.OnePage.Maui.OPClickableStack.Demo` is a peer scaffold for the
OPClickableStack workshop. It shares the OPButton demo's branding, platform
bootstrap, resources, dependencies, and source-reference layout. The stack control
and its behavior are reserved for a later increment.

Run the scaffold on Windows:

    dotnet run --project IVSoftware.OnePage.Maui.OPClickableStack.Demo -f net10.0-windows10.0.19041.0 -p:SignAssembly=false -p:GeneratePackageOnBuild=false -p:TreatWarningsAsErrors=false -p:WarningsAsErrors=


## Clickable styles

The MAUI library carries `ClickableStyles`: a named `OPButtonStyle` targeting
`OPButton`, and an implicit `OPClickableStack` style applying to derived stacks.
Both adapt to the app's light/dark theme without requiring app color resources.
The stack demo uses these package defaults directly.

The first clickable installs the dictionary into the current application's
merged resources unless an implicit `OPClickableStack` style already exists.
That type is the sentinel for app-owned styling. Apps may optionally provide:

```xml
<Style x:Key="OPButtonStyle" TargetType="op:OPButton">
    <Setter Property="TextColor" Value="Orange" />
</Style>
<Style TargetType="op:OPClickableStack" ApplyToDerivedTypes="True">
    <Setter Property="BackgroundColor" Value="Transparent" />
</Style>
```

Supply these app resources before constructing clickables. Supplying the stack
sentinel opts out of the whole default dictionary, so include `OPButtonStyle`
alongside it. A named app `OPButtonStyle` supplied on its own is also preserved.
Buttons resolve `OPButtonStyle` dynamically; an explicit per-button `Style`
remains available through normal MAUI property precedence. App resources can
also merge `<op:ClickableStyles />` explicitly when needed before any control
is created. The package does not change stack composition, metrics, glyphs,
commands, or portable ownership.

## OnePage namespace policy

Keep the package and CLR namespace plural: `IVSoftware.OnePage.Maui.Clickables`.
Individual controls remain singular, such as `OPButton` and `OPClickableStack`.
The shared foundation keeps the singular `Mappable` name. Portable peers follow
the same package-based namespace policy.

Use one XAML declaration across these libraries:

```xml
xmlns:op="http://schemas.ivsoftware.com/2026/onepage/maui/"
```

MAUI Clickables registers its native controls and the Portable Clickables
namespaces. MAUI Mappable registers its native and portable foundation namespaces.
Each assembly recommends `op`; applications may choose another prefix. Portable
libraries acquire no MAUI dependency. Keep this URI unchanged across package
versions, including its trailing slash.
