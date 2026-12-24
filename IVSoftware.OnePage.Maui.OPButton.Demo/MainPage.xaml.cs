using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Demo.Button;

namespace IVSoftware.OnePage.Maui.OPButton.Demo
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext.InitializeComponent(
                CounterBtn,
                execute => new Command<ILateralButton>(execute),
                ReadModifiers,
                (title, message) => DisplayAlertAsync(title, message, "OK"),
                text => SemanticScreenReader.Announce(text));
            StyleDrawer.RegisterItemTemplate<IVSoftware.OnePage.Portable.Demo.Templates.MenuItemWithChildren>(
                static () => new StyleMenuParent());
            BindingContext.AttachStyles(StyleButton, StyleDrawer);
            BindingContext.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(MainPageBindingContext.SelectedStyle))
                    CounterBtn.ShowStyle(BindingContext.SelectedStyle, ButtonSurface);
            };
            PaddingSlider.ValueChanged += (_, args) =>
                BindingContext.GlyphAutoPaddingCommand.Execute(args.NewValue);
        }

        new MainPageBindingContext BindingContext => (MainPageBindingContext)base.BindingContext;

        private static OnePageModifier ReadModifiers()
        {
            OnePageModifier modifiers = 0;
#if WINDOWS
            if (Microsoft.UI.Input.InputKeyboardSource
                .GetKeyStateForCurrentThread(Windows.System.VirtualKey.Menu)
                .HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down))
            {
                modifiers |= OnePageModifier.Alt;
            }
            if (Microsoft.UI.Input.InputKeyboardSource
                .GetKeyStateForCurrentThread(Windows.System.VirtualKey.Control)
                .HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down))
            {
                modifiers |= OnePageModifier.Control;
            }
#endif
            return modifiers;
        }
    }
}