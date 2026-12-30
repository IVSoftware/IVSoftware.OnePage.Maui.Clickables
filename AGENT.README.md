# Gabriel’s OnePage UI demo acceptance guide

## Drawer crossfade policy

The developer selected crossfades for every drawer transition, including opening,
dismissal and menu replacement. Native gesture engines still recognize and settle
edge input. Android projects their offset into opacity at a stationary pane; Apple
scrubs opacity with its native animator. The shared overlay fades its surface and
dimmer. Child handoffs retain the outgoing rows only as a temporary non-interactive
visual layer; source controls are never duplicated, and each retained view has one
visual owner.

Desired presentation is independent of animation progress. A new request may
supersede a closing presentation, settling the superseded completion normally.
Presentation IDs and transition revisions prevent old completion callbacks from
settling a newer presentation. Declared `IOnePageMenuItemWithChildren` entries keep
the presentation open on release. Their commands present the child directly in the
same session: the parent fades in place over 110 ms while the child travels the full
panel extent from the declared edge over 300 ms with CubicOut easing. The child's
opacity rises over 200 ms with CubicInOut easing. The panel and shield remain in place.
Both content layers reject input during the handoff without changing enabled-state
appearance; panel-water taps are ignored until it settles. The outgoing layer is then
cleared. Cancellation settles the current content and removes obsolete rows.
Leaves still dismiss. A command that deliberately closes
and reopens a different drawer can await the captured close. Completion follows the captured
closing operation and presentation ID, without re-testing the current IsPresented
projection. IsPresented changes at request time; the awaiter settles at completion.
Card glyph and chevron slots are reserved before native handlers exist. Caption
measurement is refreshed on load; an unavailable or zero native measurement keeps
the caption column automatic rather than collapsing it on the first opening.
Native side presentation must not depend on the hidden shared overlay having
nonzero arranged dimensions. Runtime acceptance is recorded per platform below;
this policy does not establish mobile runtime acceptance by itself.

When asked to “run acceptance tests” on a list of demos, run only the named
demos. Read this guide first. Preflight means inspect the sources, references
and available evidence, then stop before building, launching or interacting.
This is a walkthrough and evidence record. It does not install a test runner.

| Demo | Coverage as of December 21, 2026 |
| --- | --- |
| IVSoftware.OnePage.Maui.OPButton.Demo | [Accepted behavioral test](#opbutton) exercised on Windows Debug |
| IVSoftware.OnePage.Maui.OPClickableStack.Demo | [Golden Windows DebugNuGet walkthrough](#opclickablestack) accepted through both wraparounds |
| IVSoftware.OnePage.Maui.NavSearchBar.Demo | Discovery pending |
| IVSoftware.OnePage.Maui.Deck.Demo | Discovery pending |

## Current capstone scope — December 24, 2026

Use [the beta.0 acceptance record](verification/beta0-acceptance/README.md)
for the current MAUI on Windows results. Track Android, iOS and WinForms
separately. The developer confirmed that WinForms has no agreed acceptance
criteria or confirmed working capstones as of this date. No WinForms app
or mobile gesture is required to reproduce this Windows walkthrough.

The current OPButton [approved startup](verification/beta0-acceptance/opbutton-start.png)
has a style menu, no Home heading, the hint “Click to count · Long press for
square” and a 300 × 72 pixel counter at 150%. It supersedes only the old
startup appearance below. Keep the gesture, status and preservation checks.
The current horizontal cycle includes the six Editor presets before Empty.
After holding More, the lower selector starts again at 1 for EditorText and
reaches 7 at Empty. Use this order in place of the old immediate wrap below.
The original snapshots and historical observations remain for comparison.

## How to derive acceptance criteria

For a quick source briefing, start at `OnDescendantClickableEvent` in the
demo’s MainPage binding context. Read each event branch for the visible
result and state changes. Then check which events are handled before reaching
that sink. Use these predictions to guide live exploration, widening the
search only when something remains unexplained.

1. Record the actual build, platform, theme, display scale, window size and
   initial state. Observe first paint through settled startup. Inspect labels,
   glyphs, order, spacing, clipping, contrast, enabled states and feedback.
   Watch motion directly for jumps or stutter. A still frame cannot prove smoothness.
2. Compare the same client area at the same scale with the approved snapshot.
   Exclude OS chrome. Reject blank, obscured or early captures. Keep references
   intact. Show any difference and ask whether to adopt the current appearance.
   Record deliberate changes so future runs do not report them as regressions.
3. Explore as a curious user. Follow visible cues, information popups and menus.
   Try each reachable clickable, repeated clicks, long press, release, dismissal,
   return and newly revealed controls. During interactive discovery, pause at
   each new finding, show the evidence and invite the developer’s interpretation.
4. Ask **what is sinking the clickable event?** Find the launch page and its
   actual binding context. In these demos the root of `Framework.Model` binds
   `app`, itself an `IOnePageClickableSink`. Inspect bound objects on the root
   and descendants in process when available. Look beyond IOnePageButton.
   Match canonical OPIDs and peers, avoiding duplicate actions. Automation IDs
   can help locate a surface. Trace commands, handled flags, routed sinks and
   ordinary click handlers separately for each event. A direct command call
   cannot establish that a physical gesture reached the intended sink.
5. Ask what must change and what must survive. Give each mode a recognizable
   value. Change one, revisit the other, then switch back again. A round trip
   can reveal an extra click on release or lost state that a single click misses.
6. Check status at the same time as the visible result. Capture before, pressed,
   held and released states. Where an OPID is reported, compare it with the
   clicked item's expected identity. Try A, A, B, A to expose stale identity,
   duplicate delivery and count resets. Distinguish item identity, parent stack
   and configuration name. A correct action with the wrong report fails.
7. Save each confirmed check as a starting state, gesture, expected result,
   preserved state and evidence. Keep source predictions separate from observations
   and developer decisions. Report pass, fail, blocked or untested per scenario,
   with reproduction steps and remaining gaps. Never silently bless a discrepancy.

### Windows evidence

Verify the executable, window, foreground, bounds and target before input.
Stop on focus loss, unexpected surfaces or competing pointer movement. Capture
the app window directly with per-monitor DPI awareness. Avoid desktop captures.
Repositioning alone can miss hover. Move outside, send a small relative mouse
movement, enter, nudge about two DIPs, then exit and nudge again. Check actual
displacement. The checkbox turned teal after a movement event. Rectangular
counter hover remained inconclusive. Identical captures alone do not prove a defect.

## OPButton

[December 6 reference](verification/opbutton-portable-context/startup.png).
Use the older pale teal, rounder button. At 150% the button measured 300 × 66
pixels, with light fill #EDF7F5. The historical window includes an 11 px margin
on each side of its 540 × 1005 client area. The December 21 restyle matched
the outline and fill. Caption ink began about two pixels lower. Keep the reference.
Verify the running build anew. This guide preserves the December 21 walkthrough
from the session. Local master (d20bcdb) and the preflight checkout (758d28a)
share the same OPButton MainPage.xaml and December 6 reference. Neither contains
the demonstrated page-local OPButtonStyle override or the ui-demo-validator
folder. Do not assume the restyle or the walkthrough controller is installed.

The portable Button/MainPageBindingContext adds CounterBtn.XOP to the model.
The same clickable presents two modes. LateralButtonImpl reports gesture status.
The binding context handles counting, toggling and switching modes.

| Gesture | Required visible result | Required status |
| --- | --- | --- |
| Fresh start | Home, logo, ONEPAGE, Button Demo, instruction, Click me | Blank |
| Click once | Clicked 1 time | Released |
| Click again | Clicked 2 times | Released |
| Hold and release | Empty checkbox replaces the legend while held | Pressed → LongPressed → Released |
| Click checkbox once | Checkmark visible | Released |
| Hold and release | Clicked 2 times returns and stays at two | Pressed → LongPressed → Released |
| Hold and release again | Checkmark returns and remains checked | Pressed → LongPressed → Released |

At Pressed the previous presentation remains. At LongPressed the new one
appears. Release must not trigger an extra click. Checking does not increment
the count. Switching modes preserves both values. Status is part of the pass.
No OPID is required here. This sequence passed on Windows Debug in the original
walkthrough. Dark mode, mobile, Ctrl/Alt prompts and unchecking remain exploratory.

## OPClickableStack

**Agreed startup change.** Exactly two ellipsis buttons belong on the initial
command bar. Horizontal … selects CommandBarStack. Vertical ⋮ selects ModalStack.
Do not require historical extra icons. The [December 8 capture](verification/opclickablestack-demo/startup.png)
is entirely white. Use the [developer-approved Windows DebugNuGet startup](verification/opclickablestack-demo/OPClickableStack-b82b4d2e-592f-4dec-bcbf-316243c14b78.png)
instead. At 540 × 1005 the logo and heading appear above an open area,
“Click a command” and the two selectors. No icon list or configuration
text is visible before the first interaction. Accepted December 21, 2026.

### Golden first horizontal press

From startup, press … once. While held, an empty command row appears
above the selectors, the response reads `CommandBarStack: Pressed` and
the bottom status bar shows `Blank`. Release changes the response to
`CommandBarStack: Released: 1`. The empty row and `Blank` remain visible.
Accepted on Windows DebugNuGet.

### Golden second horizontal press

Press the same lower … again. The reserved row fills with Add, Edit, Delete
and More in that order, without shifting the selectors. The legend reads
`CommandBarStack: Pressed` and the bottom status reads `AddEditDeleteMore`.
Release shows `CommandBarStack: Released: 2`. Accepted on Windows DebugNuGet.

### Golden upper ellipsis long press

After `CommandBarStack: Released: 2`, long-press the upper … and verify
`More: Pressed` → `More: LongPressed` → `More: Released: 1`. Both stacks
stay in place and the bottom status remains `AddEditDeleteMore`. The two
ellipsis glyphs have distinct OPIDs. Accepted on Windows DebugNuGet.

### Horizontal presets in the current Prisma demo

After AddEditDeleteMore, keep pressing the lower … to advance the portable
demo's `CommandBarDemoPreset` with `NextMember()`. Expect `EditorText`,
`EditorTextLink`, `EditorLinks`, `EditorLinksBottom`, `EditorActions` and
`EditorActionsBottom`. Each presents Add, Edit, Delete and More. The last
four put glyphs above or below their captions, first on transparent links
and then on framed buttons. The next press wraps to `Empty`. Press again for `Blank`.

The command row disables `AutoRowHeight`. The glyph-only style requests
44 DIPs. Captioned buttons have a 40-DIP minimum height, 18-DIP icons
and 11-DIP text. Both caption styles use `OPStackCaptionCornerRadius`
(default 5 DIPs). The lower selector row inherits viewport sizing.

### Golden return to the lower horizontal ellipsis (original snapshot)

After `More: Released: 1`, press the lower … again. The upper command
row collapses on press, the legend reads `CommandBarStack: Pressed` and
the bottom status reads `Empty`. Release shows `CommandBarStack: Released: 1`.
Unlike `Blank`, `Empty` reserves no command row. Accepted on Windows DebugNuGet.

### Golden first three vertical presses

From the collapsed command row, press ⋮. One blank white row appears above
the selectors. The legend changes from `ModalStack: Pressed` to
`ModalStack: Released: 1` on release. The status reads `Blank1x`. In the
approved light theme the vertical bar is white and the horizontal bar is
pale teal, even for the same blank configuration. Accepted on Windows DebugNuGet.

### Legend and release count

The developer confirmed that changing OPID resets the shared count on press.
The legend shows the OPID and Pressed, then LongPressed if held. Only Released
displays the incremented count. The first release after switching shows 1.
The selector command and root sink share this state. Verify the reset live
using the two horizontal ellipses. Upper More and lower CommandBarStack
look alike but have different OPIDs. Check the configuration separately.

### Compare the declared orientation with the resolved preset

Follow each selector member's OnePagePreset attribute to the configuration
enum and read its OnePageConstraint usage. Compare that with the target
stack orientation, visible rows and reported configuration. In the Windows
DebugNuGet Interface assembly, Blank declares horizontal usage. Blank1x,
Blank2x and Blank3x declare vertical usage. ModalStackDesignTimeStyle.Blank1x
resolved to Blank in the original walkthrough. The Interface and staged
Portable.Clickables sources were corrected to use `[OnePagePreset<Blank1x>]`.
Verified and accepted in the running Windows DebugNuGet demo from startup.
Three successive ⋮ presses report `Blank1x`, `Blank2x`, then `Blank3x`
on press. Each shows `ModalStack: Pressed` followed by `ModalStack: Released: N`
with N advancing from 1 to 3. After the first configuration appears, the white
stack expands upward while the selectors stay fixed. Horizontal remains `Blank`.

### Golden ApplyCancel hover on Windows

The fourth ⋮ press replaces Blank3x with Apply above Cancel, both rounded
and outlined. The status shows `ApplyCancel` and the legend settles at
`ModalStack: Released: 4`. Nudge the pointer over Apply, then Cancel, then
outside. Only the hovered button fills pale blue. Both return to white on
exit. The legend, count and configuration remain unchanged throughout.

### Golden Apply click on Windows

Apply is white at rest, pale blue on hover and pale teal while pressed.
The legend shows `Apply: Pressed`, then `Apply: Released: 1`. Release
restores the hover fill while the pointer remains over Apply. Both buttons
remain visible and the status stays `ApplyCancel`.

### Golden ApplyCancelLink transition

After clicking Apply, press ⋮. The status changes to `ApplyCancelLink`.
Apply and Cancel become text links without outlines, retaining their positions
and the same stack height. The legend shows `ModalStack: Pressed`, then
`ModalStack: Released: 1` because the OPID changed from Apply.

### Golden ApplyCancelGOL transition

From ApplyCancelLink, press ⋮ again. Rounded outlines return without a
change in stack height. A checked glyph appears left of Apply and an
unchecked glyph left of Cancel. The status reads `ApplyCancelGOL`. The
legend changes from `ModalStack: Pressed` to `ModalStack: Released: 2`.
The developer confirmed both glyphs looked clear on the live Windows display.
Apparent softness in the capture alone does not establish a rendering defect.

### Golden ApplyCancelGOR transition

From ApplyCancelGOL, press ⋮ again. The checked glyph moves to the right
of Apply and the unchecked glyph to the right of Cancel. Rounded outlines,
button dimensions and stack height stay unchanged. The status reads
`ApplyCancelGOR`. The legend shows `ModalStack: Pressed`, then
`ModalStack: Released: 3`.

### Golden ApplyCancelLinkGOL transition

From ApplyCancelGOR, press ⋮ again. The outlines disappear and the checked
and unchecked glyphs move to the left of Apply and Cancel respectively.
The rows retain their positions and the stack height stays unchanged.
The status reads `ApplyCancelLinkGOL`. The legend shows `ModalStack: Pressed`,
then `ModalStack: Released: 4`.

### Golden ApplyCancelLinkGOR transition

From ApplyCancelLinkGOL, press ⋮ again. The links retain their positions
and remain without outlines. The checked glyph moves right of Apply and
the unchecked glyph right of Cancel. Stack height stays unchanged. The
status reads `ApplyCancelLinkGOR`. The legend shows `ModalStack: Pressed`,
then `ModalStack: Released: 5`.

### Golden modal wraparound

From ApplyCancelLinkGOR, press ⋮ once. The entire white stack collapses
on press and the status reads `Empty`. Both ellipsis selectors stay fixed.
The legend shows `ModalStack: Pressed`, then `ModalStack: Released: 6`.
Wrapping the configuration does not reset the count because the OPID
stayed the same. Leave the demo here at the end of the test.

### Replay and diagnosis

AppShell opens MainPage. On load it attaches ModalStack, CommandStack and
DemoStack XOPs. The portable [binding context](../IVSoftware.OnePage.Portable.Demo/IVSoftware.OnePage.Portable.Demo/ClickableStack/MainPageBindingContext.cs)
discovers the stacks by OPID. The [two selectors](../IVSoftware.OnePage.Portable.Demo/IVSoftware.OnePage.Portable.Demo/ClickableStack/Enums.cs)
live in DemoStack. CommandStack is the separate row with OPID CommandBarStack.
DemoStackItemClickedCommand handles selector Pressed events first. Trace other
unhandled events to the root app sink.

Run the accepted sequence in order. Compare the legend (ClickResponse)
and configuration (ConfigResponse) independently at every step. Each selector
changes its configuration on press. The release counts below assume no extra
gestures. The original walkthrough resumed from a fresh debugger instance
for the vertical cycle. Both starting points give the first vertical release 1.

| Action | Status in order | Release counts |
| --- | --- | --- |
| Lower … twice | Blank → AddEditDeleteMore | 1, 2 |
| Hold upper More, then click lower … | AddEditDeleteMore → Empty | 1, 1 |
| ⋮ four times | Blank1x → Blank2x → Blank3x → ApplyCancel | 1, 2, 3, 4 |
| Hover Apply, Cancel, outside, then click Apply | ApplyCancel | Hover unchanged, Apply 1 |
| ⋮ three times | ApplyCancelLink → ApplyCancelGOL → ApplyCancelGOR | 1, 2, 3 |
| ⋮ three more times | ApplyCancelLinkGOL → ApplyCancelLinkGOR → Empty | 4, 5, 6 |

Report the first mismatch with the starting configuration, gesture, expected
and actual legend, status and screenshot. The accepted scope covers the
sequence above. Add, Edit, Delete, Cancel clicks, simultaneous stack changes,
dark mode and mobile remain exploratory.

### Optional caption check in Windows Debug

Launch the Clickable Stack demo with the process environment variable
`ONEPAGE_VERIFY_CAPTION_REPORT` set to a writable JSON file path. Use a
fresh path each run. The check leaves the app-defined `EditorLinks` bar
visible above the original selectors. Expect Add, Edit, Delete and More
with a glyph above each caption. All fourteen entries under `checks` should
be true. Compare the measured width and height of each horizontal
button under `sizes`. They should match within half a DIP.

To check glyphs on the bottom, also set `ONEPAGE_VERIFY_GOB=1` for
that launch. Expect `EditorLinksBottom` and a fifteenth passing check,
`bottomRow`. Verify visually that Add, Edit, Delete and More share a
baseline even though the ellipsis is shorter than the other glyphs.

Set `ONEPAGE_VERIFY_GOR=1` alongside the report path to display the published
ApplyCancelGOR preset. The additional `rightAligned` check compares the
two rendered glyph centers in the right column of the 3×3 presenters.

The check records one complete horizontal cycle under `observed`.
Compact and plain buttons render their own content. For all four glyph
positions, check the two labels in the input-transparent grid sharing the
button cell. OPButton owns the accessible name, input and visual states.
The hover, pressed and normal checks drive managed button states directly.
Standalone menus retain their native image and text. Inspect the
visible row separately for clipping. Omit the variable for the normal
startup and interaction walkthrough above.

## Workspace maintenance

Default to the solution's DebugNuGet configuration whenever available unless
the developer specifies otherwise. Check Commit.All.Repos.Prisma.slnx even
when the component solution omits it. Match restore, build and launch.

Guard optional OnePage workspace imports in projects and forwarding props
with Exists on the identical Project path, preserving existing conditions,
explicit reference choices and required SDK and package imports.
