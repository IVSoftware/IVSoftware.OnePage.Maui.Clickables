using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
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
            ButtonHandler.Mapper.AppendToMapping(nameof(IView.IsEnabled), ApplyWindowsHover);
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
        /// Preserves supplied backgrounds while WinUI highlights compact glyph and link foregrounds.
        /// </summary>
        private static void ApplyWindowsHover(IButtonHandler handler, IButton view)
        {
            if (view is not Button button || handler.PlatformView is not NativeButton native)
            {
                return;
            }

            var isCompact = button is OPButton { IsCompactGlyph: true };
            var enabled = isCompact || (bool)button.GetValue(WindowsHoverEnabledProperty);
            var foregroundOnly = isCompact || (bool)button.GetValue(WindowsLinkFeedbackProperty);
            // Transparent remains the default; consumer colors own every background state.
            var background = button.BackgroundColor ?? Colors.Transparent;
            var backgroundColor = Windows.UI.Color.FromArgb(
                (byte)Math.Round(background.Alpha * 255),
                (byte)Math.Round(background.Red * 255),
                (byte)Math.Round(background.Green * 255),
                (byte)Math.Round(background.Blue * 255));
            var hoverColor = native.ActualTheme == Microsoft.UI.Xaml.ElementTheme.Dark
                ? Windows.UI.Color.FromArgb(0xFF, 0x71, 0xF4, 0xFF)
                : Windows.UI.Color.FromArgb(0xFF, 0x00, 0x81, 0x8F);
            if (WindowsHoverResources.TryGetValue(native, out var previous) &&
                (!enabled || previous.ForegroundOnly != foregroundOnly ||
                 (foregroundOnly && (!previous.Foreground.Color.Equals(hoverColor) ||
                     !previous.BackgroundColor.Equals(backgroundColor)))))
            {
                previous.Detach(native);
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

            var feedback = WindowsHoverResources.GetValue(native,
                _ => new WindowsFeedback(native, foregroundOnly, hoverColor, backgroundColor));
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
            feedback.RefreshForeground(native);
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
            internal WindowsFeedback(NativeButton native, bool foregroundOnly, Windows.UI.Color hoverColor,
                Windows.UI.Color backgroundColor)
            {
                ForegroundOnly = foregroundOnly;
                BackgroundColor = backgroundColor;
                // Initialize before publishing the brush to WinUI's resource consumers.
                Foreground = new NativeBrush(hoverColor);
                // Populate a fresh dictionary through its indexer: Add rejects resolved theme keys.
                if (foregroundOnly)
                {
                    var background = new NativeBrush(backgroundColor);
                    Keys = new object[] { "ButtonBackground", WindowsHoverBrushKey, "ButtonBackgroundPressed",
                        "ButtonBackgroundDisabled", "ButtonForegroundPointerOver", "ButtonForegroundPressed" };
                    foreach (var key in Keys.Take(4))
                    {
                        Resources[key] = background;
                    }
                    Resources[Keys[4]] = Foreground;
                    Resources[Keys[5]] = Foreground;
                    native.PointerEntered += OnPointerEntered;
                    native.PointerExited += OnPointerExited;
                }
                else
                {
                    Keys = new object[] { WindowsHoverBrushKey };
                    Resources[WindowsHoverBrushKey] = new NativeBrush(
                        Windows.UI.Color.FromArgb(0x33, 0x70, 0xB7, 0xFF));
                }
            }

            internal bool ForegroundOnly { get; }
            internal Windows.UI.Color BackgroundColor { get; }
            internal NativeResources Resources { get; } = new();
            internal NativeBrush Foreground { get; }
            internal object[] Keys { get; }

            private bool _pointerOver;
            private Microsoft.UI.Xaml.Media.Brush? _normalForeground;

            /// <summary>
            /// Colors MAUI's native content without feeding pointer state back into managed styling.
            /// </summary>
            internal void RefreshForeground(NativeButton native)
            {
                if (!ForegroundOnly)
                {
                    return;
                }
                if (_pointerOver && native.IsEnabled)
                {
                    if (!ReferenceEquals(native.Foreground, Foreground))
                    {
                        _normalForeground = native.Foreground;
                        native.Foreground = Foreground;
                    }
                }
                else if (ReferenceEquals(native.Foreground, Foreground))
                {
                    if (_normalForeground is { } normal)
                    {
                        native.Foreground = normal;
                    }
                    else
                    {
                        native.ClearValue(Microsoft.UI.Xaml.Controls.Control.ForegroundProperty);
                    }
                }
            }

            internal void Detach(NativeButton native)
            {
                native.PointerEntered -= OnPointerEntered;
                native.PointerExited -= OnPointerExited;
                _pointerOver = false;
                RefreshForeground(native);
            }

            private void OnPointerEntered(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
            {
                _pointerOver = true;
                RefreshForeground((NativeButton)sender);
            }

            private void OnPointerExited(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
            {
                _pointerOver = false;
                RefreshForeground((NativeButton)sender);
            }
        }
    }
}
#endif
