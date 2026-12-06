using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Clickables.Events;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace IVSoftware.OnePage.Portable.Demo.Button
{
    public enum CommandBindingToggle
    {
        NormalBinding,
        AlternateBinding,
        MainWaitAsync,
    }

    public interface ILateralButton : IOnePageButton
    {
        bool? IsChecked { get; set; }
        string Text { get; set; }
        string Status { get; }
    }

    /// <summary>
    /// Owns the button workshop's state, commands, and routed clickable sink.
    /// </summary>
    public class MainPageBindingContext
        : INotifyPropertyChanged
        , IOnePageClickableSink
    {
        public MainPageBindingContext()
        {
            Framework.Model.SetBoundAttributeValue(this, "app");
        }

        /// <summary>
        /// Attaches this page's button and platform services without introducing a MAUI dependency.
        /// </summary>
        /// <remarks>
        /// The page calls this once after XAML initialization, on the UI thread.
        /// </remarks>
        public void InitializeComponent(
            ILateralButton counterButton,
            Func<Action<ILateralButton>, ICommand> createCommand,
            Func<OnePageModifier> readModifiers,
            Func<string, string, Task> showAlertAsync,
            Action<string> announce)
        {
            _readModifiers = readModifiers;
            _showAlertAsync = showAlertAsync;
            _announce = announce;
            CounterButtonClickedCommand = createCommand(OnCounterButtonClicked);
            CounterButtonAlternateClickedCommand = createCommand(OnCounterButtonAlternateClicked);
            CounterButtonLongPressedCommand = createCommand(OnCounterButtonLongPressed);
            OnPropertyChanged(nameof(CounterButtonClickedCommand));
            OnPropertyChanged(nameof(CounterButtonAlternateClickedCommand));
            OnPropertyChanged(nameof(CounterButtonLongPressedCommand));
            CounterBtn = counterButton;
        }

        Func<OnePageModifier> _readModifiers = () => 0;
        Func<string, string, Task> _showAlertAsync = (_, _) => Task.CompletedTask;
        Action<string> _announce = _ => { };

        public ILateralButton CounterBtn
        {
            get => _counterBtn;
            private set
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


        public ICommand CounterButtonClickedCommand { get; private set; } = null!;
        private void OnCounterButtonClicked(ILateralButton context)
        {
            if (CounterBtn.IsLongPress)
            {
                Debug.WriteLine("Counter click ignored due to long press.");
            }
            else if (_readModifiers().HasFlag(OnePageModifier.Alt))
            {
                // ALT modifier is present
                CommandBindingToggle = CommandBindingToggle.AlternateBinding;

                _ = _showAlertAsync(
                    "Alternate Clicked", $"Switching to {CommandBindingToggle}");
            }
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

                    _announce(CounterBtn.Text);
                }
            }
        }
        public ICommand CounterButtonAlternateClickedCommand { get; private set; } = null!;
        private void OnCounterButtonAlternateClicked(ILateralButton context)
        {
            bool isControl = _readModifiers().HasFlag(OnePageModifier.Control);

            if (isControl)
            {
                // CONTROL modifier is present
                CommandBindingToggle = CommandBindingToggle.NormalBinding;

                _ = _showAlertAsync(
                    "Alternate Clicked", $"Switching to {CommandBindingToggle}");
            }
            else
            {
                _ = _showAlertAsync("Alternate Clicked", "Binding succeeded!");
            }
        }

        public ICommand CounterButtonLongPressedCommand { get; private set; } = null!;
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
                                if (
                                    _readModifiers().HasFlag(OnePageModifier.Control))
                                {
                                    e.Handled = true;

                                    // CONTROL modifier is present
                                    _ = e.RunAsync(async () =>
                                    {
                                        try
                                        {
                                            _ = _showAlertAsync(
                                                "MainPage", $"Click to continue");
                                        }
                                        catch (Exception ex)
                                        {
                                            Debug.Fail(ex.Message);
                                        }
                                    });
                                }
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
