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

**On a serious note:** We strive to avoid breaking changes in all but the most dire circumstances. However, we reserve the right to introduce breaking changes in any prerelease prior to the stable release of 1.0.0.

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
bootstrap, resources, dependencies, and source-reference layout. Its CommandStack
keeps automatic row sizing off; DemoStack requests seven percent of the viewport.

Run the scaffold on Windows:

    dotnet run --project IVSoftware.OnePage.Maui.OPClickableStack.Demo -f net10.0-windows10.0.19041.0 -p:SignAssembly=false -p:GeneratePackageOnBuild=false -p:TreatWarningsAsErrors=false -p:WarningsAsErrors=


## Clickable styles

The NuGet library supplies `ClickableStyles`, including its orientation-dependent
stack background, horizontal glyph styling, and vertical button/link appearances.
Defaults do not require app-owned colors or fonts. The stack demo consumes these
vertical defaults; its smaller horizontal glyph font is a deliberate app override.

The existing `OPButton` controls, enum identities, glyph catalog, command routing
and portable owners are retained. Horizontal buttons keep `OPButtonStyle` and the
compact `OPClickableStackButton` class. Vertical buttons show full member names,
release the default glyph style and generated icon font, and use the
`OPVerticalStackButton` class. The stack updates these classes when Orientation
changes, retaining unrelated app classes and explicit per-button styles.

The library's implicit stack style contains an Orientation trigger. Vertical
background defaults to white in the light theme and `#1E1E1E` in the dark theme;
horizontal background uses a quiet mint/teal chrome surface. A one-DIP rule
overlays the top edge of visible vertical stacks and shares the horizontal
background color. It is input-transparent and stays at the outer edge.
Vertical content starts eight DIPs below that edge by default. The inset is added
once to the total stack height, outside the clickable rows: it does not reduce
button heights or change the requested height of each AutoRowHeight row.
`AppThemeBinding` tracks the app's effective theme. These are portable library surface defaults,
not a claim to reproduce every platform's native system color exactly.

### Override colors and borders

App, page or individual stack resources can override the following keys.
Colors use `Color` resources; border width uses `x:Double` in DIPs.

| Resource keys | Controls |
| --- | --- |
| `OPHorizontalStackBackgroundLight`, `OPHorizontalStackBackgroundDark` | Horizontal chrome and vertical top rule |
| `OPStackTopRuleThickness` | Vertical top rule thickness; default 1 DIP, 0 hides it |
| `OPVerticalStackTopPadding` | Vertical top inset; default 8 DIPs, 0 removes it |
| `OPVerticalStackBackgroundLight`, `OPVerticalStackBackgroundDark` | Vertical stack surface |
| `OPVerticalButtonBackgroundLight`, `OPVerticalButtonBackgroundDark` | Filled button background |
| `OPVerticalButtonBorderLight`, `OPVerticalButtonBorderDark` | Filled button border color |
| `OPVerticalButtonBorderWidth` | Filled button border width; default 1 |
| `OPVerticalButtonMinimumWidth` | Minimum text-button width including its internal padding; default 120 DIPs |
| `OPVerticalButtonTextLight`, `OPVerticalButtonTextDark` | Filled button text |
| `OPVerticalLinkTextLight`, `OPVerticalLinkTextDark` | Link appearance text |

For example, place these in the consuming app's ResourceDictionary:

```xml
<Color x:Key="OPVerticalStackBackgroundLight">White</Color>
<Color x:Key="OPVerticalStackBackgroundDark">#202020</Color>
<Color x:Key="OPVerticalButtonBackgroundLight">WhiteSmoke</Color>
<Color x:Key="OPVerticalButtonBackgroundDark">#303030</Color>
<Color x:Key="OPVerticalButtonBorderLight">SlateGray</Color>
<Color x:Key="OPVerticalButtonBorderDark">LightSlateGray</Color>
<x:Double x:Key="OPVerticalButtonBorderWidth">2</x:Double>
<x:Double x:Key="OPVerticalStackTopPadding">8</x:Double>
<x:Double x:Key="OPVerticalButtonMinimumWidth">120</x:Double>
```

Colors are consumed through dynamic resources inside theme bindings. App resource
overrides, including those supplied by merged dictionaries before the first
clickable is constructed, are preserved during automatic default registration.
Page and stack resource overrides use normal MAUI resource lookup.
Vertical buttons fill one content-sized center column with flexible gutters.
Native measurement chooses the widest label plus the selected style's
padding, with the configured minimum applied to each button. The shared column
gives all buttons that width. The existing 500-DIP grid maximum remains in place;
the horizontal glyph stack retains its width binding and star columns. The top
rule spans the full modal surface, independently of the button widths.

The native VerticalTopPadding bindable property also accepts a local per-stack
override. Its style default follows Orientation, and horizontal or empty stacks
receive no added height.

### Select button or link appearance

`OPVerticalStackItemStyle` selects the vertical item appearance. Its default base
is `OPVerticalButtonStyle`, with a pale aqua light-theme fill, a deep teal
dark-theme fill, rounded corners and a configurable border. This palette takes
visual direction from Dalikt's filled action buttons captured on the S10e; it
does not import Dalikt resources or depend on its app. Override
the selector to choose the library's transparent, borderless link appearance:

```xml
<Style x:Key="OPVerticalStackItemStyle"
       TargetType="Button"
       BaseResourceKey="OPVerticalLinkStyle" />
```

Place this override in app resources for all vertical stacks, or in one stack's
Resources for that stack. Use `BaseResourceKey="OPVerticalButtonStyle"` for filled
buttons. Both remain `OPButton` instances with the same input and command behavior;
link appearance changes the background, border and text color, not event ownership.
Neither style changes the established AutoRowHeight authority rule.

The vertical switch explicitly releases the dynamic horizontal glyph style;
clearing only a manual Style value leaves the dynamic resource active
and can keep the button transparent. Returning to horizontal reinstalls its
glyph resource after releasing the temporary null style. Explicit per-button
styles remain preserved.

`OPVerticalTextButtonStyle` supplies their shared text sizing and padding.
Consumers may replace any named style or derive a replacement selector from a
library appearance using BaseResourceKey and add their own setters. Dynamic style
inheritance lets the selector follow overridden base styles. Explicit per-button
Style and local property values retain normal MAUI precedence.

### Default registration and complete replacements

The first clickable installs the dictionary into the current application's
merged resources unless an implicit `OPClickableStack` style already exists.
That type remains the existing sentinel for a complete app-owned replacement.
When automatic installation runs, it omits every key the app already supplies,
preserving named styles, color resources, numeric resources and style classes.
Overriding a color or `OPVerticalStackItemStyle` does not require the sentinel.

`OPButtonStyle` remains an independently overridable named horizontal glyph style.
Supplying the implicit stack sentinel opts out of the whole library dictionary;
include the needed button styles and orientation rules yourself in that case.
Apps can also explicitly merge `<op:ClickableStyles />` before their own overriding
resources. No demo-only implementation is required for the library defaults.

## Item command binding

`IOnePageClickableStack.ItemClickedCommand` is a nullable portable `ICommand`,
defaulting to null. `OPClickableStackImpl` stores and executes it. The MAUI
`OPClickableStack.ItemClickedCommand` exposes a two-way bindable wrapper through
the existing PCI stream. The portable peer remains the source of the command;
MAUI adds no execution handler.
It replaces the former stack `Command` property. Bind it to the ordinary
application BindingContext:

```xml
<op:OPClickableStack
    StackConfig="{x:Type bc:DemoStackConfig}"
    AutoRowHeight="0.07"
    ItemClickedCommand="{Binding DemoStackItemClickedCommand}" />
```

The portable implementation subscribes once to its own
`DescendantClickableEvent` during construction. Each event creates one
`ClickableCommandContext`: `Sender` is the event's originating sender, and
`EventArgs` is the original `ClickableEventArgs` instance. The portable owner
passes that same context to `CanExecute` and, when allowed, `Execute`.
WinForms and other portable consumers can assign an existing `ICommand`
through the interface and use the same execution path.

All descendant event types are forwarded, including Pressed, Clicked,
LongPressed and Released. The command chooses which to handle; the stack
does not automatically set Handled. Changes to `context.EventArgs.Handled`
or `Result` affect the ongoing dispatch. Setting Handled (or supplying a Result)
short-circuits the walk before it reaches ancestor sinks. Leaving the event
unhandled lets it continue through the existing XML ancestry.

`OPClickableStack` and its portable peer remain sink implementers. The demo's
`MainPageBindingContext` also retains its top-level XML sink role: its bound
`DemoStackItemClickedCommand` gets first refusal on DemoStack events, handles
the configured Pressed actions, and leaves unhandled input to the existing
top-level sink.
The native OPButton's inherited Command remains unchanged.

## Automatic row height

`AutoRowHeight` means **the height of each row when visible, regardless of the
number of rows**. Each visible row receives the same requested height; increasing
the number of rows increases the total stack height rather than dividing a fixed
height between rows. Horizontal stacks place buttons in one row. Vertical stacks
place each active configuration member in its own row in one column and refresh
the layout when Orientation changes.

There is no direct native XAML equivalent for this per-row contract.
`HeightRequest` applies to the entire control. `AutoRowHeight` is a custom
OnePage bindable property and can itself be configured in XAML.

`OPClickableStack.AutoRowHeight` is a nullable viewport fraction. Its default,
`null`, gives the button style precedence: rows containing buttons use Auto
measurement in both horizontal and vertical stacks, fitting the styled button
height plus margin and container padding. In a horizontal row, the tallest button
determines that row's content height. Set `AutoRowHeight="0.07"` to
request seven percent of the owning page's allocated content height, clamped to
48–72 DIPs for the complete row including vertical spacing. With this non-null
override, the computed row height coerces the button dimensions instead of the
button style sizing the row. Horizontal glyph buttons remain square; vertical
text buttons receive only the height override, leaving width to normal button
styling and measurement. Until a valid viewport is available, styled buttons
continue to size their rows.

`AutoRowHeight` is the sole stack-specific height setting. The old `ButtonHeight`
property has been retired. Read-only row and button dimensions are calculated
only while a viewport override can be applied; otherwise they are null.
Returning to `null` releases the generated height requests so current native
styles resume sizing. Package styles supply 44-DIP square horizontal glyph buttons
and a 48-DIP minimum row, including a reserved Blank row. Vertical text buttons
keep the normal button style's font, padding, background and natural width.

The platform follows the nearest ContentPage's root content surface on load,
reparenting and resize. A root ScrollView contributes its viewport height, never
its scrollable content height or this stack's own height. The host owns safe-area
layout; the demo uses `SafeAreaEdges="Container"`. Auto sizing waits for a valid
positive viewport measurement. Without a separate ContentPage content viewport
(including a stack used directly as the page content), it retains styled sizing.
Empty stacks still collapse and Blank still reserves one row. Vertical modal
presets Blank1x, Blank2x and Blank3x reserve one, two and three rows without
buttons. When auto sizing is off, each blank modal row uses the stack's styled
MinimumHeightRequest. The demo modal stack uses AutoRowHeight="0.07" in an Auto
host row, so all configured rows contribute to its requested height.

ModalStackDesignTimeStyle.ApplyCancel redirects to the ApplyCancel configuration.
Its Apply and Cancel members declare the existing Checked and Unchecked catalog
glyphs. Horizontal presentation resolves those declarations through the same
glyph path as command-bar presets; vertical presentation shows Apply and Cancel
as normal text buttons. Preset names are not used as glyph identities.

This increment stopped at source review (FAF); build and runtime rendering,
including Android rotation and iOS safe-area behavior, remain unverified.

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
