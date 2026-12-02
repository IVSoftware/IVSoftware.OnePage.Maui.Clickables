using IVSoftware.OnePage.Maui.Mappable.Util;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.PCI;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.Portable;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Maui.Clickables;

/// <summary>
/// Presents a portable OnePage peer through the chosen native MAUI control.
/// </summary>
/// <remarks>
/// The partial keyword allows platform-specific implementation features.
/// </remarks>
public partial class OPButton
: Button
, IOnePageClickable
, IMauiPropertyChangedInterop
{
    /// <summary>
    /// Creates the portable peer around this platform endpoint.
    /// </summary>
    public OPButton()
    {
        PortableContext = new OPClickableImpl(this);
    }

    /// <summary>
    /// Retains the supplied portable peer without creating another owner.
    /// </summary>
    public OPButton(IOnePagePortableContext portable)
    {
        ((IOnePagePlatformContext)this).PortableContext = portable;
    }

    public new event EventHandler? Clicked
    {
        add => PortableContext.Clicked += value;
        remove => PortableContext.Clicked -= value;
    }

    public new event EventHandler? Pressed
    {
        add => PortableContext.Pressed += value;
        remove => PortableContext.Pressed -= value;
    }

    public new event EventHandler? Released
    {
        add => PortableContext.Released += value;
        remove => PortableContext.Released -= value;
    }

    public event EventHandler<ClickableEventArgs>? LongPressed
    {
        add
        {
            PortableContext.LongPressed += value;
        }

        remove
        {
            PortableContext.LongPressed -= value;
        }
    }

    /// <summary>
    /// Factory getter for PCI.
    /// </summary>
    private MauiPropertyChangedInterop PCI
    {
        get
        {
            if (_pci is null)
            {
                _pci = new(this, propertyName => base.OnPropertyChanged(propertyName), OnPropertyChanged);
            }
            return _pci;
        }
    }
    MauiPropertyChangedInterop? _pci = null;

    /// <summary>
    /// Exposes the single portable behavior and model owner.
    /// </summary>
    public IOnePageClickable PortableContext
    {
        get => _portableContext;
        private set
        {
            if (ReferenceEquals(_portableContext, value))
                return;

            if (value is not IOnePagePortableContext portable)
            {
                this.ThrowHard<InvalidCastException>($"{nameof(PortableContext)} must be IOnePagePortableContext");
                return;
            }

            if (_portableContext is not null ||
                (portable.PlatformContext is { } platform && !ReferenceEquals(platform, this)))
            {
                this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                return;
            }

            _portableContext = value;
            PCI.Attach(portable);
            InitializeClickableInput();
            OnPropertyChanged();
        }
    }
    IOnePageClickable _portableContext = null!;

    /// <summary>
    /// Delegates identity assignment to the portable owner.
    /// </summary>
    public Enum OnePageId { get => PortableContext.OnePageId; set => PortableContext.OnePageId = value; }

    /// <summary>
    /// Exposes the portable owner's canonical model node.
    /// </summary>
    public XElement XOP => PortableContext.XOP;

    /// <summary>
    /// Delegates model admission to the portable owner.
    /// </summary>
    public XElement PXOP { get => PortableContext.PXOP; set => PortableContext.PXOP = value; }

    /// <summary>
    /// Exposes the portable owner's lookup scope.
    /// </summary>
    public DualKeyLookup? DKL => PortableContext.DKL;

    /// <summary>
    /// Identifies this control as the platform endpoint.
    /// </summary>
    public IOnePageClickable PlatformContext => this;

    IOnePagePortableContext IOnePagePlatformContext.PortableContext
    {
        get => (IOnePagePortableContext)PortableContext;
        set
        {
            if(value is IOnePageClickable valid)
            {
                PortableContext = valid;
            }
            else
            {
                this.ThrowHard<InvalidCastException>($"{nameof(IOnePagePlatformContext.PortableContext)} must be IOnePageClickable");
            }
        }
    }
    public TimeSpan LongPressDelay { get => PortableContext.LongPressDelay; set => PortableContext.LongPressDelay = value; }

    /// <summary>
    /// Delegates width tracking to the portable button or the default clickable peer.
    /// </summary>
    public bool WidthTracksHeight
    {
        get => PortableContext switch
        {
            IOnePageButton button => button.WidthTracksHeight,
            OPClickableImpl clickable => clickable.WidthTracksHeight,
            _ => throw new NotSupportedException("The portable peer does not support width tracking."),
        };
        set
        {
            switch (PortableContext)
            {
                case IOnePageButton button:
                    button.WidthTracksHeight = value;
                    break;
                case OPClickableImpl clickable:
                    clickable.WidthTracksHeight = value;
                    break;
                default:
                    throw new NotSupportedException("The portable peer does not support width tracking.");
            }
        }
    }

    /// <summary>
    /// Exposes the long-press state owned by the portable peer.
    /// </summary>
    public bool IsLongPress => PortableContext.IsLongPress;

    /// <summary>
    /// Exposes the authority dictionary owned by the portable peer.
    /// </summary>
    public PCIAuthorityDictionary PCIAuthorities => PortableContext.PCIAuthorities;

    IOnePagePortableContext IOnePageMappable.PortableContext => PortableContext.PortableContext;

    IOnePagePlatformContext? IOnePageMappable.PlatformContext => PortableContext.PlatformContext;

    public bool IsOnePageClickableSource { get => PortableContext.IsOnePageClickableSource; set => PortableContext.IsOnePageClickableSource = value; }

    void IMauiPropertyChangedInterop.PublishPropertyChanged(PropertyChangeNotification notification)
    {
        PropertyChanged?.Invoke(notification.Sender, notification.Args);
    }

    private void InitializeClickableInput()
    {
        base.Clicked += async (sender, e) => await PerformClickableEvent(
            sender, new ClickableEventArgs(e, ClickableEventType.Clicked));
        base.Pressed += async (sender, e) => await PerformClickableEvent(
            sender, new ClickableEventArgs(e, ClickableEventType.Pressed));
        base.Released += async (sender, e) => await PerformClickableEvent(
            sender, new ClickableEventArgs(e, ClickableEventType.Released));
    }

    public Task PerformClickableEvent(object? sender, ClickableEventArgs e)
    {
        return PortableContext.PerformClickableEvent(sender, e);
    }

    /// <summary>
    /// Enters a raw local notification through the composed PCI boundary.
    /// </summary>
    protected new virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PCI.OnPropertyChanged(propertyName);

    /// <summary>
    /// Projects component-specific values in overrides, then completes PCI through base.
    /// </summary>
    protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        PCI.OnPropertyChanged(sender, e);
        switch (e.PropertyName)
        {
            case nameof(OnePageId):
                OnOnePageIdChanged(e);
                break;
        }
    }

    /// <summary>
    /// Publishes PCI independently of the inherited native notification event.
    /// </summary>
    public new event PropertyChangedEventHandler? PropertyChanged;

    public static readonly BindableProperty StdIconNameProperty =
    BindableProperty.Create(
        nameof(OnePageId),
        typeof(Enum),
        typeof(OPButton),
        default(Enum),
        propertyChanged: OnOnePageIdChanged);

    private static void OnOnePageIdChanged(BindableObject bindable, object oldValue, object newValue)
    {
        (bindable as OPButton)?.OnOnePageIdChanged(new(nameof(OnePageId)));
    }

    private void OnOnePageIdChanged(PropertyChangedEventArgs e)
    {
        FontFamily = OnePageId.ToCssFontName();
        Text = OnePageId.ToGlyph();
    }
}

