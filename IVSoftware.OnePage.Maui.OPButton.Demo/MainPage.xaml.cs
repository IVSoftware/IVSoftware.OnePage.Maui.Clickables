using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Clickables.Events;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace IVSoftware.OnePage.Maui.OPButton.Demo
{
    enum CommandBindingToggle
    {
        NormalBinding,
        AlternateBinding,

        MainWaitAsync,
    }

    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext.CounterBtn = CounterBtn;
        }
        new MainPageBindingContext BindingContext => (MainPageBindingContext)base.BindingContext;
    }

#if false
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext.PropertyChanged += (sender, e) =>
            {
                switch (e.PropertyName)
                {
                    case nameof(CommandBindingToggle):
                        OnCommandBindingToggleChanged();
                        break;
                }
            };
        }

        private void OnCommandBindingToggleChanged()
        {
            var path = BindingContext.CommandBindingToggle switch
            {
                CommandBindingToggle.NormalBinding =>
                    nameof(MainPageBindingContext.CounterButtonClickedCommand),
                CommandBindingToggle.AlternateBinding =>
                    nameof(MainPageBindingContext.CounterButtonAlternateClickedCommand),
                _ => throw new NotImplementedException(
                    $"Bad case: {BindingContext.CommandBindingToggle.ToFullKey()}")
            };

            CounterBtn.RemoveBinding(Button.CommandProperty);
            CounterBtn.ClearValue(Button.CommandProperty);
            CounterBtn.SetBinding(Button.CommandProperty, new Binding(path, BindingMode.OneWay));
        }
        new MainPageBindingContext BindingContext => (MainPageBindingContext)base.BindingContext;
    }
#endif

    class MainPageBindingContext
        : INotifyPropertyChanged
        , IOnePageClickableSink
    {
        public MainPageBindingContext()
        {
            CounterButtonClickedCommand = new Command<ILateralButton>(OnCounterButtonClicked);
            
            CounterButtonAlternateClickedCommand = new Command<ILateralButton>(OnCounterButtonAlternateClicked);

            CounterButtonLongPressedCommand = new Command<ILateralButton>(OnCounterButtonLongPressed);

            Framework.Model.SetBoundAttributeValue(this, "app");
        }

        public ILateralButton CounterBtn
        {
            get => _counterBtn;
            internal set
            {
                if (!Equals(_counterBtn, value))
                {
                    _counterBtn = value;
                    Framework.Model.Add(CounterBtn.XOP);
                    OnPropertyChanged();
                }
            }
        }
        ILateralButton _counterBtn = null!;

        public bool? CounterButtonIsChecked
        {
            get => _counterButtonIsChecked;
            set
            {
                if (!Equals(_counterButtonIsChecked, value))
                {
                    _counterButtonIsChecked = value;
                    OnPropertyChanged();
                }
            }
        }
        bool? _counterButtonIsChecked = default;

        public CommandBindingToggle CommandBindingToggle
        {
            get => _commandBindingToggle;
            set
            {
                if (!Equals(_commandBindingToggle, value))
                {
                    _commandBindingToggle = value;
                    OnPropertyChanged();
                }
            }
        }
        CommandBindingToggle _commandBindingToggle = default;


        public ICommand CounterButtonClickedCommand { get; }
        private void OnCounterButtonClicked(ILateralButton context)
        {
            if (CounterBtn.IsLongPress)
            {
                Debug.WriteLine("Counter click ignored due to long press.");
            }
#if WINDOWS
            else if (Microsoft.UI.Input.InputKeyboardSource
                .GetKeyStateForCurrentThread(Windows.System.VirtualKey.Menu)
                .HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down))
            {
                // ALT modifier is present
                CommandBindingToggle = CommandBindingToggle.AlternateBinding;

                _ = App.Current?.MainPage.DisplayAlertAsync(
                    "Alternate Clicked", $"Switching to {CommandBindingToggle}", "OK");
            }
#endif
            else
            {
                if (CounterBtn.WidthTracksHeight)
                {
                    CounterButtonIsChecked = CounterButtonIsChecked != true;
                }
                else
                {
                    _count++;

                    if (_count == 1)
                        CounterBtn.Text = $"Clicked {_count} time";
                    else
                        CounterBtn.Text = $"Clicked {_count} times";

                    SemanticScreenReader.Announce(CounterBtn.Text);
                }
            }
        }
        public ICommand CounterButtonAlternateClickedCommand { get; }
        private void OnCounterButtonAlternateClicked(ILateralButton context)
        {
            bool isControl = false;

#if WINDOWS
            isControl = Microsoft.UI.Input.InputKeyboardSource
                .GetKeyStateForCurrentThread(Windows.System.VirtualKey.Control)
                .HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
#endif

            if (isControl)
            {
                // CONTROL modifier is present
                CommandBindingToggle = CommandBindingToggle.NormalBinding;

                _ = App.Current?.MainPage.DisplayAlertAsync(
                    "Alternate Clicked", $"Switching to {CommandBindingToggle}", "OK");
            }
            else
            {
                _ = App.Current?.MainPage.DisplayAlertAsync("Alternate Clicked", "Binding succeeded!", "OK");
            }
        }

        public ICommand CounterButtonLongPressedCommand { get; }
        private void OnCounterButtonLongPressed(ILateralButton context)
        {
            CounterBtn.WidthTracksHeight = !CounterBtn.WidthTracksHeight;
        }
        int _count = 0;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public void SinkClickableEvent(object sender, ClickableEventArgs e)
        {
            ClickableSink.SinkClickableEvent(sender, e);
        }

        public IOnePageClickableSink ClickableSink
        {
            get
            {
                if (_clickableSink is null)
                {
                    _clickableSink = new OPClickableSinkImpl();
                    ClickableSink.DescendantClickableEvent += async (sender, e) =>
                    {
                        switch (e.EventType)
                        {
                            case ClickableEventType.Pressed:
#if WINDOWS
                                if (
                                    Microsoft.UI.Input.InputKeyboardSource
                                    .GetKeyStateForCurrentThread(Windows.System.VirtualKey.Control)
                                    .HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down))
                                {
                                    e.Handled = true;

                                    // CONTROL modifier is present
                                    _ = e.RunAsync(async () =>
                                    {
                                        try
                                        {
                                            _ = App.Current?.MainPage.DisplayAlertAsync(
                                                "MainPage", $"Click to continue", "OK");
                                        }
                                        catch (Exception ex)
                                        {
                                            Debug.Fail(ex.Message);
                                        }
                                    });
                                }
#endif
                                break;
                            case ClickableEventType.Clicked:
                                break;
                            case ClickableEventType.LongPressed:
                                break;
                            case ClickableEventType.Released:
                                break;
                            default:
                                this.ThrowHard<NotSupportedException>($"The {e.EventType.ToFullKey()} case is not supported.");
                                break;
                        }
                    };
                }
                return _clickableSink;
            }
        }
        IOnePageClickableSink? _clickableSink = null;


        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler<ClickableEventArgs>? DescendantClickableEvent;
    }
}
