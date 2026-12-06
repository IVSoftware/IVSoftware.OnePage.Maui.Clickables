#if WINDOWS
using Microsoft.Maui;
using Microsoft.Maui.Handlers;
using System.Linq;
using System.Runtime.CompilerServices;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
using NativeResources = Microsoft.UI.Xaml.ResourceDictionary;
using NativeBrush = Microsoft.UI.Xaml.Media.SolidColorBrush;

namespace IVSoftware.OnePage.Maui.Clickables
{
    public partial class ClickableStyles
    {
        private const string WindowsHoverMapping = "OnePageWindowsHover";
        private const string WindowsHoverBrushKey = "ButtonBackgroundPointerOver";
        private static readonly ConditionalWeakTable<NativeButton, WindowsFeedback> WindowsHoverResources = new();

        /// <summary>
        /// Opts styled buttons into native feedback without changing managed pointer state.
        /// </summary>
        internal static readonly BindableProperty WindowsHoverEnabledProperty = BindableProperty.CreateAttached(
            WindowsHoverMapping, typeof(bool), typeof(ClickableStyles), false,
            propertyChanged: UpdateWindowsFeedback);

        /// <summary>
        /// Requests foreground-only feedback for a normal text link.
        /// </summary>
        internal static readonly BindableProperty WindowsLinkFeedbackProperty = BindableProperty.CreateAttached(
            "OnePageWindowsLinkFeedback", typeof(bool), typeof(ClickableStyles), false,
            propertyChanged: UpdateWindowsFeedback);

        static ClickableStyles()
        {
            ButtonHandler.Mapper.AppendToMapping(WindowsHoverMapping, ApplyWindowsHover);
            ButtonHandler.Mapper.AppendToMapping(nameof(IView.Background), ApplyWindowsHover);
            ButtonHandler.Mapper.AppendToMapping(nameof(ITextStyle.TextColor), ApplyWindowsHover);
            ButtonHandler.Mapper.AppendToMapping(nameof(OPButton.WidthTracksHeight), ApplyWindowsHover);
        }

        private static void UpdateWindowsFeedback(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is Button button && button.Handler is { } handler)
            {
                handler.UpdateValue(WindowsHoverMapping);
            }
        }

        /// <summary>
        /// Keeps compact glyphs and text links transparent while WinUI highlights their foreground.
        /// </summary>
        private static void ApplyWindowsHover(IButtonHandler handler, IButton view)
        {
            if (view is not Button button || handler.PlatformView is not NativeButton native)
            {
                return;
            }

            var isCompact = button is OPButton { WidthTracksHeight: true };
            var enabled = isCompact || (bool)button.GetValue(WindowsHoverEnabledProperty);
            var foregroundOnly = isCompact || (bool)button.GetValue(WindowsLinkFeedbackProperty);
            if (WindowsHoverResources.TryGetValue(native, out var previous) &&
                (!enabled || previous.ForegroundOnly != foregroundOnly))
            {
                native.Resources.MergedDictionaries.Remove(previous.Resources);
                WindowsHoverResources.Remove(native);
                // Restore MAUI's current values when a retained button changes presentation.
                Microsoft.Maui.Platform.ButtonExtensions.UpdateBackground(native, view);
                Microsoft.Maui.Platform.ButtonExtensions.UpdateTextColor(native, (ITextStyle)button);
            }
            if (!enabled)
            {
                return;
            }

            var feedback = WindowsHoverResources.GetValue(native, _ => new WindowsFeedback(foregroundOnly));
            var changed = false;
            // Enumerate local entries; ContainsKey also resolves merged/theme resources.
            foreach (var entry in native.Resources.ToArray())
            {
                if (feedback.Keys.Contains(entry.Key))
                {
                    native.Resources.Remove(entry.Key);
                    changed = true;
                }
            }
            if (!native.Resources.MergedDictionaries.Contains(feedback.Resources))
            {
                native.Resources.MergedDictionaries.Add(feedback.Resources);
                changed = true;
            }
            if (foregroundOnly)
            {
                var color = native.ActualTheme == Microsoft.UI.Xaml.ElementTheme.Dark
                    ? Windows.UI.Color.FromArgb(0xFF, 0xA8, 0xD4, 0xFF)
                    : Windows.UI.Color.FromArgb(0xFF, 0x00, 0x4C, 0x99);
                if (!feedback.Foreground.Color.Equals(color))
                {
                    feedback.Foreground.Color = color;
                    changed = true;
                }
            }
            if (!changed)
            {
                return;
            }

            // Refresh configuration changes only; never mutate managed colors on pointer entry/exit.
            var requestedTheme = native.RequestedTheme;
            native.RequestedTheme = native.ActualTheme == Microsoft.UI.Xaml.ElementTheme.Dark
                ? Microsoft.UI.Xaml.ElementTheme.Light
                : Microsoft.UI.Xaml.ElementTheme.Dark;
            native.RequestedTheme = requestedTheme;
        }

        /// <summary>
        /// Owns one button's native feedback resources for its current presentation.
        /// </summary>
        private sealed class WindowsFeedback
        {
            internal WindowsFeedback(bool foregroundOnly)
            {
                ForegroundOnly = foregroundOnly;
                // Populate a fresh dictionary through its indexer: Add rejects resolved theme keys.
                if (foregroundOnly)
                {
                    var transparent = new NativeBrush(Windows.UI.Color.FromArgb(0, 0, 0, 0));
                    Keys = new object[] { "ButtonBackground", WindowsHoverBrushKey, "ButtonBackgroundPressed",
                        "ButtonBackgroundDisabled", "ButtonForegroundPointerOver", "ButtonForegroundPressed" };
                    foreach (var key in Keys.Take(4))
                    {
                        Resources[key] = transparent;
                    }
                    Resources[Keys[4]] = Foreground;
                    Resources[Keys[5]] = Foreground;
                }
                else
                {
                    Keys = new object[] { WindowsHoverBrushKey };
                    Resources[WindowsHoverBrushKey] = new NativeBrush(
                        Windows.UI.Color.FromArgb(0x33, 0x70, 0xB7, 0xFF));
                }
            }

            internal bool ForegroundOnly { get; }
            internal NativeResources Resources { get; } = new();
            internal NativeBrush Foreground { get; } = new();
            internal object[] Keys { get; }
        }
    }
}
#endif
