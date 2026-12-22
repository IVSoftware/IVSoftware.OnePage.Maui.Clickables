# Gabriel’s OnePage UI demo acceptance guide

When asked to “run acceptance tests” on a list of demos, run only the named
demos. Read this guide first. Preflight means inspect the sources, references
and available evidence, then stop before building, launching or interacting.
This is a walkthrough and evidence record. It does not install a test runner.

| Demo | Coverage as of December 21, 2026 |
| --- | --- |
| IVSoftware.OnePage.Maui.OPButton.Demo | [Accepted behavioral test](#opbutton) exercised on Windows Debug |
| IVSoftware.OnePage.Maui.OPClickableStack.Demo | [Preflight](#opclickablestack) with developer-confirmed two-button startup requirement |
| IVSoftware.OnePage.Maui.NavSearchBar.Demo | Discovery pending |
| IVSoftware.OnePage.Maui.Deck.Demo | Discovery pending |

## How to derive acceptance criteria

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
is entirely white. Obtain a settled image and ask before establishing a baseline.

### Source findings and proposed first walkthrough

AppShell opens MainPage. On load it attaches ModalStack, CommandStack and
DemoStack XOPs. The portable [binding context](../IVSoftware.OnePage.Portable.Demo/IVSoftware.OnePage.Portable.Demo/ClickableStack/MainPageBindingContext.cs)
discovers the stacks by OPID. The [two selectors](../IVSoftware.OnePage.Portable.Demo/IVSoftware.OnePage.Portable.Demo/ClickableStack/Enums.cs)
live in DemoStack. CommandStack is the separate row with OPID CommandBarStack.
DemoStackItemClickedCommand handles selector Pressed events first. Trace other
unhandled events to the root app sink. Verify each prediction in the live demo.

1. Check the logo, heading, manifest, both selectors and both feedback areas.
   Record settled text after model attachment. Configuration callbacks can
   replace initial strings. ClickResponse reports item events. The bottom
   ConfigResponse status bar reports configuration names.
2. Press … repeatedly. Expect Hidden → Blank → AddEditDeleteMore → Hidden.
   Distinguish a reserved empty row from a collapsed one. Exercise every
   exposed item, including More, and follow any resulting UI.
3. Press ⋮ through a full cycle. Debug declarations suggest Hidden → Blank1x
   → Blank2x → Blank3x → ApplyCancel → ApplyCancelLink → ApplyCancelGOL
   → ApplyCancelGOR → ApplyCancelLinkGOL → ApplyCancelLinkGOR → Hidden.
   Check row counts, text, link appearance and left/right glyph placement.
   Exercise Apply and Cancel in each visible variant. Compare the bottom report
   with the resolved configuration type. Hidden maps to Empty and Blank1x to Blank.
4. Keep one stack populated while cycling the other. Check retained state,
   reachability, clipping, movement and stale targets. Hold a selector to see
   whether one press advances exactly once. Watch transitions live.
5. For events reaching the root sink, look for the item OPID and Pressed,
   LongPressed on a hold, then Released with a consecutive release count.
   Try A, A, B, A and check for 1, 2, 1, 1. Confirm where handled events stop.
   Do not transfer OPButton's counter semantics to a release counter.

No live OPClickableStack result has been established by this preflight.

## Workspace maintenance

Guard optional OnePage workspace imports in projects and forwarding props
with Exists on the identical Project path, preserving existing conditions,
explicit reference choices and required SDK and package imports.
