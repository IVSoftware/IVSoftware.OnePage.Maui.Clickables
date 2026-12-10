using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Maui.Mappable;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Maui.Clickables
{
    /// <summary>
    /// Presents the portable peer through the selected native control.
    /// </summary>
    partial class OPClickableStack 
        : TemplatedView
        , IOnePagePlatformContext
    {
        /// <summary>
        /// Creates the portable peer around this platform endpoint.
        /// </summary>
        public OPClickableStack()
        {
            PortableContext = new OPClickableStackImpl(this);
        }

        /// <summary>
        /// Retains the supplied portable peer.
        /// </summary>
        public OPClickableStack(IOnePagePortableContext portable)
        {
            ((IOnePagePlatformContext)this).PortableContext = portable;
        }

        /// <summary>
        /// Retains the portable owner and completes the reciprocal attachment.
        /// </summary>
        public OPClickableStackImpl PortableContext
        {
            get => _portableContext!;
            private set
            {
                if (ReferenceEquals(_portableContext, value))
                {
                    return;
                }

                IOnePagePortableContext portable = value;
                if (_portableContext is not null ||
                    (portable.PlatformContext is { } platform && !ReferenceEquals(platform, this)))
                {
                    throw new InvalidOperationException("A OnePage peer is already attached.");
                }

                _portableContext = value;
                portable.PropertyChanged += OnPortablePropertyChanged;
                portable.PlatformContext = this;
                InitializeComponent();
                _isPlatformComponentInitialized = true;
                OnPropertyChanged();
                NotifyPlatformComponentCreated();
            }
        }
        private OPClickableStackImpl? _portableContext;

        IOnePagePortableContext IOnePageMappable.PortableContext => PortableContext;

        IOnePagePortableContext IOnePagePlatformContext.PortableContext
        {
            get => PortableContext;
            set
            {
                if (value is not OPClickableStackImpl portable)
                {
                    throw new ArgumentException("Expected the matching OPClickableStackImpl portable peer.", nameof(value));
                }

                PortableContext = portable;
            }
        }

        public IOnePagePlatformContext PlatformContext => this;

        private void InitializeComponent()
        {
            ClickableStyles.EnsureDefaults();

            ControlTemplate = new ControlTemplate(() => Grid);
            IsVisible = PortableContext.RowCount > 0;
            Loaded += OnViewportLoaded;
            Unloaded += OnViewportUnloaded;
        }

        public new void SetValue(BindableProperty property, object? value)
        {
            var auth = PortableContext.PCIAuthorities[property.PropertyName ?? string.Empty];
            using (auth.RequestAuthority(Provenance.Bindable))
            {
                base.SetValue(property, value);
            }
        }

        public new void SetValue(BindablePropertyKey propertyKey, object? value)
        {
            var auth = PortableContext.PCIAuthorities[propertyKey.BindableProperty.PropertyName ?? string.Empty];
            using (auth.RequestAuthority(Provenance.Bindable))
            {
                base.SetValue(propertyKey, value);
            }
        }

        public static readonly BindableProperty OnePageIdProperty =
            BindableProperty.Create(
                nameof(OnePageId),
                typeof(Enum),
                typeof(OPClickableStack),
                default(Enum));

        public Enum OnePageId
        {
            get => PortableContext.OnePageId;
            set => PortableContext.OnePageId = value;
        }

        public XElement XOP => PortableContext.XOP;

        public XElement PXOP
        {
            get => PortableContext.PXOP;
            set => PortableContext.PXOP = value;
        }

        public IOnePageDualKeyLookup? DKL => PortableContext.DKL;

        public XBoundAttribute XBA => ((IOnePageMappable)PortableContext).XBA;

        /// <summary>
        /// Exposes the component contract selected by the portable peer.
        /// </summary>
        public Type? DerivedOnePageInterface => PortableContext.DerivedOnePageInterface;

        /// <summary>
        /// Replays pending native notifications after reciprocal peer attachment.
        /// </summary>
        protected virtual void OnPortableContextChanged()
        {
            if (_portableContext is not null)
            {
                if (_offlineQueue?.DequeueAllAndDispose(onDispose: () => _offlineQueue = null) is { } offlineQueue)
                {
                    while (offlineQueue.TryDequeue(out var e))
                    {
                        OnPropertyChanged(e.PropertyName);
                    }
                }
            }
        }

        private PCIOfflineQueue? _offlineQueue;

        #region P L A T F O R M    C O M P O N E N T    V I A B I L I T Y
        /// <summary>
        /// Announces each initialized native component to the attached portable peer and other listeners.
        /// </summary>
        public event EventHandler? PlatformComponentCreated;

        /// <summary>
        /// Publishes native availability when a handler supplies its platform component.
        /// </summary>
        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
            NotifyPlatformComponentCreated();
        }

        /// <summary>
        /// Completes native setup before notifying lifecycle observers.
        /// </summary>
        protected virtual void OnPlatformComponentCreated(EventArgs e)
        {
            PlatformComponentCreated?.Invoke(this, e);
        }

        private void NotifyPlatformComponentCreated()
        {
            if (Handler?.PlatformView is { } platformComponent)
            {
                if (_isPlatformComponentInitialized &&
                    !ReferenceEquals(_createdPlatformComponent, platformComponent))
                {
                    _createdPlatformComponent = platformComponent;
                    OnPlatformComponentCreated(EventArgs.Empty);
                }
            }
            else
            {
                // A retained peer can acquire another native lifetime after disconnection.
                _createdPlatformComponent = null;
            }
        }

        private bool _isPlatformComponentInitialized;
        private object? _createdPlatformComponent;
        #endregion P L A T F O R M    C O M P O N E N T    V I A B I L I T Y

        private void OnPortablePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (ReferenceEquals(sender, _portableContext))
            {
                OnPropertyChanged(sender, e);
            }
        }

        /// <summary>
        /// Publishes native changes under the portable peer's shared authority.
        /// </summary>
        [Canonical("MAUI ONLY: Override the MAUI native property change stream. Request native authority")]
        protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            if (this.HandleMauiNativePropertyChange(
                    propertyName,
                    base.OnPropertyChanged,
                    OnPropertyChanged) == HandleMauiNativePropertyResult.Offline)
            {
                (_offlineQueue ??= new PCIOfflineQueue()).Enqueue(propertyName);
            }
        }

        /// <summary>
        /// Projects the winning change and publishes it through MAUI.
        /// </summary>
        [Canonical("All INPCs pass through here regardless of provenance.")]
        protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            var auth = PortableContext.PCIAuthorities[e.PropertyName ?? string.Empty];

            this.UpdateTwoWayBinding(auth.Authority, e.PropertyName);

            using (auth.RequestAuthority(Provenance.Platform))
            {
                // Add component-specific projection here, under the current authority.
                switch (e.PropertyName)
                {
                    case nameof(PortableContext):
                        OnPortableContextChanged();
                        break;
                    case nameof(Orientation):
                    case nameof(RowHeight):
                        ConfigurePlatform(auth);
                        break;
                }
                base.OnPropertyChanged(e.PropertyName);
            }
        }
    }
}
