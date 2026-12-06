using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using SQLite;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Xml.Linq;
namespace IVSoftware.OnePage.Portable.Demo.ClickableStack
{
    /// <summary>
        /// Handles command input and remains the top-level XML sink for unhandled events.
    /// </summary>
    public class MainPageBindingContext : INotifyPropertyChanged, IOnePageClickableSink
    {
        public MainPageBindingContext()
        {
            Framework.Model.SetBoundAttributeValue(this, "app");
            Framework.Model.Changed += (sender, e) =>
            {
                switch (e.ObjectChange)
                {
                    case XObjectChange.Add:
                        switch (sender)
                        {
                            case XElement xop:
                                switch (xop.ToOPID())
                                {
                                    case OPComponents.ModalStack:
                                        if((ModelStack = xop.To<IOnePageClickableStack>()) is not null)
                                        {
                                            OnDemoStackConfigurationChanged(DemoStack, EventArgs.Empty);
                                        }
                                        else
                                        {
                                            Debug.Fail("Expecting not null.");
                                        }
                                        break;
                                    case OPComponents.CommandBarStack:
                                        if ((CommandBarStack = xop.To<IOnePageClickableStack>()) is null)
                                        {
                                            Debug.Fail("Expecting not null.");
                                        }
                                        break;
                                    case OPComponents.DemoStack:
                                        if ((DemoStack = xop.To<IOnePageClickableStack>()) is not null)
                                        {
                                            DemoStack.ConfigurationChanged -= OnDemoStackConfigurationChanged;
                                            OnDemoStackConfigurationChanged(this, EventArgs.Empty);
                                            DemoStack.ConfigurationChanged += OnDemoStackConfigurationChanged;
                                        }
                                        else
                                        {
                                            Debug.Fail("Expecting not null.");
                                        }
                                        break;
                                    default:
                                        break;
                                }
                                break;
                            case XBoundAttribute xba:
                                switch (xba.Parent?.ToOPID())
                                {
                                    default:
                                        break;
                                }
                                break;
                        }
                        break;
                    case XObjectChange.Value:
                        break;
                    default:
                        break;
                }
            };
        }

        private void OnDemoStackConfigurationChanged(object sender, EventArgs e)
        {
            if ((sender as IOnePageClickableStack)?.StackConfig is { } type)
            {
                IconManifest = $"· {string.Join("\n· ", Enum.GetNames(type))}";
            }
        }

        IOnePageClickableStack ModelStack { get; set; } = null!;
        IOnePageClickableStack CommandBarStack { get; set; } = null!;
        IOnePageClickableStack DemoStack { get; set; } = null!;

        /// <summary>
        /// Describes the last command handled by this page's sink.
        /// </summary>
        public string Status
        {
            get => _status;
            private set
            {
                if (!Equals(_status, value))
                {
                    _status = value;
                    OnPropertyChanged();
                }
            }
        }
        string _status = "Click a command";

        public string IconManifest
        {
            get => _iconManifest;
            set
            {
                if (!Equals(_iconManifest, value))
                {
                    _iconManifest = value;
                    OnPropertyChanged();
                }
            }
        }
        string _iconManifest = string.Empty;


        int _clickCount;

        /// <summary>
        /// Relays each routed event once and handles ordinary demo command clicks.
        /// </summary>
        public void SinkClickableEvent(object sender, ClickableEventArgs e)
        {
            if (e.Visited.Add(this))
            {
                DescendantClickableEvent?.Invoke(this, e);
                if (sender is IOnePageMappable opm)
                {  
                    if (!e.Handled)
                    {
                        switch (e.EventType)
                        {
                            case ClickableEventType.Pressed:
                                if (!Equals(_prevCick, opm.OnePageId))
                                {
                                    _prevCick = opm.OnePageId;
                                    _clickCount = 0;
                                }
                                Status = $"{opm.OnePageId}: {e.EventType}";
                                break;
                            case ClickableEventType.Clicked:
                                break;
                            case ClickableEventType.LongPressed:
                                Status = $"{opm.OnePageId}: {e.EventType}";
                                break;
                            case ClickableEventType.Released:
                                Status = $"{opm.OnePageId}: {e.EventType}: {++_clickCount}";
                                break;
                            default:
                                break;
                        }
                    }
#if DEBUG
                    var model = Framework.Model.ToString();
                    { }
#endif                  
                }
            }
            else
            {
                this.ThrowHard<InvalidOperationException>("CRITICAL FAULT: Unexpected Reentry");
            }
        }
        Enum? _prevCick;

        private bool OnInfoOverlayPressed(object sender, ItemClickedCommandContext context)
        {
            return false;
        }

        private bool OnNavSearchBarPressed(object sender, ItemClickedCommandContext context)
        {
            return false;
        }

        private bool OnContentDeckPressed(object sender, ItemClickedCommandContext context)
        {
            return false;
        }

        private bool OnModalStackPressed(object sender, ItemClickedCommandContext context)
        {
            if (!Equals(_prevCick, DemoStackConfig.ModalStack))
            {
                _prevCick = context.Item.OnePageId;
                _clickCount = 0;
            }
            Status = $"{DemoStackConfig.ModalStack}: {ClickableEventType.Pressed}";
            ModalStackPreset = ModalStackPreset.NextMember();
            return true;
        }
        ModalStackDesignTimeStyle ModalStackPreset
        {
            get => _modalStackPreset;
            set
            {
                if (!Equals(_modalStackPreset, value))
                {
                    _modalStackPreset = value;
                    ModelStack.Configure(ModalStackPreset);
                    OnPropertyChanged();
                }
            }
        }
        ModalStackDesignTimeStyle _modalStackPreset = ModalStackDesignTimeStyle.Hidden;

        private bool OnCommandBarStackPressed(object sender, ItemClickedCommandContext context)
        {
            if (!Equals(_prevCick, DemoStackConfig.CommandBarStack))
            {
                _prevCick = context.Item.OnePageId;
                _clickCount = 0;
            }
            Status = $"{DemoStackConfig.CommandBarStack}: {ClickableEventType.Pressed}";
            
            CommandBarStackPreset = CommandBarStackPreset.NextMember();
            return true;
        }
        CommandBarStackDesignTimeStyle CommandBarStackPreset
        {
            get => _commandBarStackPreset;
            set
            {
                if (!Equals(_commandBarStackPreset, value))
                {
                    _commandBarStackPreset = value;
                    CommandBarStack.Configure(CommandBarStackPreset);
                    OnPropertyChanged();
                }
            }
        }
        CommandBarStackDesignTimeStyle _commandBarStackPreset = default;


        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        /// <summary>
        /// Receives a platform-created command while keeping the demo model portable.
        /// </summary>
        public void InitializeComponent(Func<Action<ItemClickedCommandContext>, ICommand> createCommand)
        {
            DemoStackItemClickedCommand = createCommand(OnDemoStackItemClicked);
            OnPropertyChanged(nameof(DemoStackItemClickedCommand));
        }

        /// <summary>
        /// Gives DemoStack's command first refusal before events reach this model's XML sink.
        /// </summary>
        /// <remarks>
        /// Handled presses stop at the stack. Other events continue to SinkClickableEvent
        /// through the existing XML ancestry with the same event arguments.
        /// </remarks>
        public ICommand DemoStackItemClickedCommand { get; private set; } = null!;

        private void OnDemoStackItemClicked(ItemClickedCommandContext context)
        {
            if (
                !context.Handled 
                && context.EventArgs.EventType == ClickableEventType.Pressed )
            {
                switch (context.Item.OnePageId)
                {
                    case DemoStackConfig.InfoOverlay:
                        context.Handled = OnInfoOverlayPressed(context.Item, context);
                        break;
                    case DemoStackConfig.NavSearchBar:
                        context.Handled = OnNavSearchBarPressed(context.Item, context);
                        break;
                    case DemoStackConfig.ContentDeck:
                        context.Handled = OnContentDeckPressed(context.Item, context);
                        break;
                    case DemoStackConfig.ModalStack:
                        context.Handled = OnModalStackPressed(context.Item, context);
                        break;
                    case DemoStackConfig.CommandBarStack:
                        context.Handled = OnCommandBarStackPressed(context.Item, context);
                        break;
                    default:
                        break;
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler<ClickableEventArgs>? DescendantClickableEvent;
    }
}
