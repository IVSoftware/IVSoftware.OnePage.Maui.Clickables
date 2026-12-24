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

After Maui.Clickables clears NuGet.org, switch the demos to that package in DebugNuGet, verify both Clickables packages in the resolved graphs and repeat both walkthroughs. Keep Android, iOS and WinForms results separate. WinForms has no agreed acceptance criteria or confirmed working capstones as of this review.
