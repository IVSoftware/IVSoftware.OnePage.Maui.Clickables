using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
namespace IVSoftware.OnePage.Portable.Demo.ClickableStack
{
    /// <summary>
    /// Receives command clicks through the application's XML ancestry and publishes demo feedback.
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
                                            OnConfigurationChanged(DemoStack, EventArgs.Empty);
                                        }
                                        else
                                        {
                                            Debug.Fail("Expecting not null.");
                                        }
                                        break;
                                    case OPComponents.CommandBarStack:
                                        if ((CommandBarStack = xop.To<IOnePageClickableStack>()) is not null)
                                        {
                                            OnConfigurationChanged(DemoStack, EventArgs.Empty);
                                        }
                                        else
                                        {
                                            Debug.Fail("Expecting not null.");
                                        }
                                        break;
                                    case OPComponents.DemoStack:
                                        if ((DemoStack = xop.To<IOnePageClickableStack>()) is not null)
                                        {
                                            OnConfigurationChanged(DemoStack, EventArgs.Empty);
                                        }
                                        else
                                        {
                                            Debug.Fail("Expecting not null.");
                                        }
                                        DemoStack?.ConfigurationChanged += OnConfigurationChanged;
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

        private void OnConfigurationChanged(object sender, EventArgs e)
        {
            switch ((sender as IOnePageMappable)?.OnePageId)
            {
                case OPComponents.DemoStack:
                    if((sender as IOnePageClickableStack)?.StackConfig is { } type)
                    {
                        IconManifest = $"· {string.Join("\n· ", Enum.GetNames(type))}";
                    }
                    break;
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
                                switch (opm.OnePageId)
                                {
                                    case DemoStackConfig.InfoOverlay:
                                        e.Handled = OnInfoOverlayPressed(sender, e);
                                        break;
                                    case DemoStackConfig.NavSearchBar:
                                        e.Handled = OnNavSearchBarPressed(sender, e);
                                        break;
                                    case DemoStackConfig.ContentDeck:
                                        e.Handled = OnContentDeckPressed(sender, e);
                                        break;
                                    case DemoStackConfig.ModalStack:
                                        e.Handled = OnModalStackPressed(sender, e);
                                        break;
                                    case DemoStackConfig.CommandBarStack:
                                        e.Handled = OnCommandBarStackPressed(sender, e);
                                        break;
                                    default:
                                        break;
                                }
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

        private bool OnInfoOverlayPressed(object sender, ClickableEventArgs e)
        {
            return true;
        }

        private bool OnNavSearchBarPressed(object sender, ClickableEventArgs e)
        {
            return true;
        }

        private bool OnContentDeckPressed(object sender, ClickableEventArgs e)
        {
            return true;
        }

        private bool OnModalStackPressed(object sender, ClickableEventArgs e)
        {
            return true;
        }

        private bool OnCommandBarStackPressed(object sender, ClickableEventArgs e)
        {
            CommandBarStack.Configure<AddEditDeleteMore>();
            return true;
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        internal void InitializeComponent(params IOnePagePortableContext[] impls)
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler<ClickableEventArgs>? DescendantClickableEvent;
    }
}
