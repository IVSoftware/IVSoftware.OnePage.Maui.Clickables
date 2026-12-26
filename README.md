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

# Put a OnePage button on a MAUI page

Already have the `EditorActions` enum from [Portable.Clickables](https://www.nuget.org/packages/IVSoftware.OnePage.Portable.Clickables/1.0.0-beta.0#readme-body-tab)? Use it for one **Edit** button or let MAUI display the whole command bar. Your page keeps its usual `BindingContext`.

## Start with Edit

Install `IVSoftware.OnePage.Maui.Clickables`. Add these namespaces to your page, replacing `MyApp` with the namespace containing your public enum.

```xml
xmlns:op="http://schemas.ivsoftware.com/2026/onepage/maui/"
xmlns:local="clr-namespace:MyApp"
```

Place this button in the page layout. Bind `EditCommand` to an `ICommand` on your view model.

```xml
<op:OPButton
    Text="Edit"
    OnePageId="{x:Static local:EditorActions.Edit}"
    Command="{Binding EditCommand}" />
```

`OPButton` derives from the MAUI `Button`. Its portable peer tracks the identity and handles press, long press and release. Set `WidthTracksHeight="True"` for a square button.

## Show the whole bar

Follow the [OnePage font setup](https://github.com/IVSoftware/IVSoftware.OnePage.Portable.Interface/blob/master/REFERENCE.md) for the built-in glyphs. Replace the single button with this stack.

```xml
<op:OPClickableStack
    StackConfig="{x:Type local:EditorActions}"
    ItemClickedCommand="{Binding EditorCommand}" />
```

The stack displays Add, Edit, Delete and More in enum order. Reuse the `ItemClickedCommandContext` handler from the portable example for `EditorCommand`. Check `context.EventArgs.EventType` for `Clicked` and use `context.Item.OnePageId` to identify the action. Set `context.EventArgs.Handled` when the action is complete.

## Offer Apply and Cancel

The built-in `ApplyCancelGOL` preset places a check box to the left of each caption. Use `ApplyCancelGOR` for the right side, or `ApplyCancelLink` for plain text links.

```xml
<op:OPClickableStack
    Orientation="{x:Static op:ClickableStackOrientation.Vertical}"
    StackConfig="{x:Type op:ApplyCancelGOL}"
    AutoRowHeight="0.07"
    ItemClickedCommand="{Binding DecisionCommand}" />
```

Each row requests 7% of the viewport height, subject to the stack’s size limits. Set `AutoRowHeight="{x:Null}"` to let the style determine row height.

## Open a menu from More

Using the `EditorMenu` enum from the portable example, place the drawer last in the page’s outer grid so it can cover the content.

```xml
<op:OPMenuDrawer
    x:Name="EditorDrawer" />
```

Call `EditorDrawer.Present<EditorMenu>()` from the page’s **More** handler. The enum selects the edge and supplies the choices.

## Customize the controls

The library installs its default styles automatically. Override named resources in your app or on an individual stack. See the [style and sizing reference](https://github.com/IVSoftware/IVSoftware.OnePage.Maui.Clickables/blob/master/STYLING.md) for colors, borders, links and row sizing.

### Portable-first drawer item presentations

Declare `[OnePageType<TContract>]` on the portable menu member. The portable
contract is an interface; it references no MAUI types. A public native
`MenuDrawerItemView` implements that contract and provides a public parameterless
constructor. The drawer infers the unique implementation from Common.TypeCache's
loaded-type inventory. No template registration or native type attribute is
required in MainPage. Load the presentation assembly before presenting its menu,
and preserve reflection-discovered presentation types/constructors when trimming.

Each drawer retains one presentation per enum-valued item identity and contract.
The source-owned button remains the input/navigation owner and the application
BindingContext remains independent. Missing, ambiguous or nonconstructible
implementations use the retained button with a diagnostic once per contract.
Unannotated items retain ordinary button presentation. Separate app demo
assemblies can supply different implementations; loading competing implementations
for one contract is ambiguous and does not select an arbitrary winner.
