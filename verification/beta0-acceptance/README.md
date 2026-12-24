# Maui.Clickables 1.0.0-beta.0 acceptance

December 24, 2026 · MAUI on Windows x64 · light theme · 150% scaling

Both DebugNuGet walkthroughs passed using pointer input. Both dependency graphs resolved Portable.Clickables 1.0.0-beta.0 from NuGet and Maui.Clickables from the local project.

## OPButton

The [approved startup](opbutton-start.png) includes the style menu, hint and 300 × 72 counter. Click twice to count to 2. Hold until the empty square appears and release without incrementing. Click to check it. Hold to return to 2 and hold again to restore the checked square. The pressed, long-pressed and released states appeared in sequence and both values survived the round trip.

[Button captures](button.png)

## OPClickableStack

Start with two ellipsis selectors. Advance the horizontal selector through Blank and AddEditDeleteMore. Hold More and verify Pressed, LongPressed and Released with count 1. Advance through EditorText, EditorTextLink, EditorLinks, EditorLinksBottom, EditorActions, EditorActionsBottom and Empty. The lower selector counted from 1 to 7.

Advance the vertical selector through Blank1x, Blank2x, Blank3x and ApplyCancel. Hover over Apply, Cancel and outside the controls to verify color restoration. Press Apply to see the teal feedback and release for count 1. Advance through ApplyCancelLink, ApplyCancelGOL, ApplyCancelGOR, ApplyCancelLinkGOL, ApplyCancelLinkGOR and Empty. The final selector count was 6.

[Horizontal captures](horizontal.png) · [Vertical captures](vertical.png)

## Release and follow-up

All four packaged assemblies passed strong-name verification. The separate Release stack build launched. Pointer activity stopped both guarded attempts before the first test click. Release gesture behavior remains unverified.

## Published package replay — December 24, 2026

**OPButton and OPClickableStack both passed** the same DebugNuGet walkthroughs on MAUI Windows x64 at 150% scaling. The captures linked above are from the earlier mixed run.

Both demos resolved Portable.Clickables and Maui.Clickables 1.0.0-beta.0 as packages from NuGet.org. The restore graphs and runtime manifests contained no Clickables project references. The SHA-256 hashes of both output DLLs matched their installed package files in each demo.

| Assembly | SHA-256 |
| --- | --- |
| Portable.Clickables | 517806418A94195696F0E001D464291D7AF43EDAE49CA398FCD3B0D1125DD7B6 |
| Maui.Clickables | 0D8EA28DD3E8747BDE0D373A694F690ADB89C1126FF23A19928889BF8C02ECFC |

Excluding window chrome, 16 of 16 button captures and 45 of 47 stack captures matched the earlier run pixel for pixel. The two remaining frames showed nine changed pixels each along the Edit border when pressing and releasing the horizontal selector after holding More. The preset, status, event counts and round-trip behavior matched.

This replay exercised the published Release libraries inside DebugNuGet demos. Android, iOS and WinForms remain separate and untested here.
