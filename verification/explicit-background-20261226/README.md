# Explicit background on compact Windows glyph buttons

Helios, December 26, 2026.

Compact glyphs and text links retain foreground-only pointer feedback. Their
normal, pointer-over, pressed and disabled background resources now use the
managed BackgroundColor, falling back to transparent. A changed or cleared
background invalidates the retained feedback resources so they are rebuilt from
the current value. Layout, glyph fitting and portable behavior are unchanged.

The Views Demo Windows Debug build passed with 20 warnings and zero errors.
Desktop RTS left responsive process 10432, window 19465718, on the landing page.
The existing XAML BackgroundColor="Red" rendered visibly. UI Automation measured
60 by 60 physical pixels at 120 DPI: 48 by 48 DIPs. A direct app-window capture
contained 3536 pure-red pixels inside that button rectangle. The capture also
shows that the glyph itself remains tiny; fixing that is a separate increment.

Evidence: C:/Users/tomgr/.codex/visualizations/2026/12/26/01a2b2e6-298d-74f1-ac12-ff53cc4c9e84/views-red-button.png
and views-red-button.json in the same directory.

Pointer-over, pressed, disabled, runtime color changes and clearing are covered
by the resource-selection implementation but were not separately exercised in
this live check. Android and iOS were not built or run; the change is Windows-only.
