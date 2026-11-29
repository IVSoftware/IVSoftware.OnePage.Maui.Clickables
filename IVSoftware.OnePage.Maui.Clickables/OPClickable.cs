using IVSoftware.OnePage.Maui.Mappable.Util;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Xml.Linq;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Maui.Clickables;

/// <summary>
/// Presents native MAUI clickable input and local events through one portable peer.
/// </summary>
public partial class OPClickable
    : ContentView
    , IOnePageClickable
    , IMauiPropertyChangedInterop
{
    /// <summary>
    /// Creates the portable peer around this platform endpoint.
    /// </summary>
    public OPClickable()
    {
        AttachClickable(this is IOnePageClickableSource
            ? new OPClickableSourceImpl(this)
            : new OPClickableImpl(this));
        InitializeSurface();
        InitializeButton();
    }

    /// <summary>
    /// Retains the supplied portable peer without creating another owner.
    /// </summary>
    public OPClickable(IOnePagePortableContext portable)
    {
        AttachClickable(portable);
        InitializeSurface();
        InitializeButton();
    }

    private readonly Button _button = new();

    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(OPClickable), string.Empty,
        propertyChanged: (bindable, _, value) => ((OPClickable)bindable)._button.Text = (string?)value);

    public string? Text
    {
        get => (string?)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(
        nameof(FontSize), typeof(double), typeof(OPClickable), Button.FontSizeProperty.DefaultValue,
        propertyChanged: (bindable, _, value) => ((OPClickable)bindable)._button.FontSize = (double)value);

    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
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
    public IOnePagePortableContext PortableContext => PCI.PortableContext;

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
    public IOnePagePlatformContext PlatformContext => this;

    IOnePagePortableContext IOnePagePlatformContext.PortableContext
    {
        get => PortableContext;
        set => AttachClickable(value);
    }

    /// <summary>
    /// Dispatches input through the retained portable owner.
    /// </summary>
    public Task PerformClickableEvent(object? sender, ClickableEventArgs e)
        => ((IOnePageClickable)PortableContext).PerformClickableEvent(sender, e);

    public event EventHandler? Clicked { add => ((IOnePageClickable)PortableContext).Clicked += value; remove => ((IOnePageClickable)PortableContext).Clicked -= value; }
    public event EventHandler? Pressed { add => ((IOnePageClickable)PortableContext).Pressed += value; remove => ((IOnePageClickable)PortableContext).Pressed -= value; }
    public event EventHandler? LongPressed { add => ((IOnePageClickable)PortableContext).LongPressed += value; remove => ((IOnePageClickable)PortableContext).LongPressed -= value; }
    public event EventHandler? Released { add => ((IOnePageClickable)PortableContext).Released += value; remove => ((IOnePageClickable)PortableContext).Released -= value; }

    public event EventHandler<OnePagePointerEventArgs>? PointerEntered { add => ((IOnePageClickable)PortableContext).PointerEntered += value; remove => ((IOnePageClickable)PortableContext).PointerEntered -= value; }
    public event EventHandler<OnePagePointerEventArgs>? PointerMoved { add => ((IOnePageClickable)PortableContext).PointerMoved += value; remove => ((IOnePageClickable)PortableContext).PointerMoved -= value; }
    public event EventHandler<OnePagePointerEventArgs>? PointerExited { add => ((IOnePageClickable)PortableContext).PointerExited += value; remove => ((IOnePageClickable)PortableContext).PointerExited -= value; }
    public event EventHandler<OnePagePointerEventArgs>? PointerProximityChanged { add => ((IOnePageClickable)PortableContext).PointerProximityChanged += value; remove => ((IOnePageClickable)PortableContext).PointerProximityChanged -= value; }

    public event EventHandler<OnePagePanEventArgs>? PanStarted { add => ((IOnePageClickable)PortableContext).PanStarted += value; remove => ((IOnePageClickable)PortableContext).PanStarted -= value; }
    public event EventHandler<OnePagePanEventArgs>? PanUpdated { add => ((IOnePageClickable)PortableContext).PanUpdated += value; remove => ((IOnePageClickable)PortableContext).PanUpdated -= value; }
    public event EventHandler<OnePagePanEventArgs>? PanCompleted { add => ((IOnePageClickable)PortableContext).PanCompleted += value; remove => ((IOnePageClickable)PortableContext).PanCompleted -= value; }
    public event EventHandler<OnePagePanEventArgs>? PanCanceled { add => ((IOnePageClickable)PortableContext).PanCanceled += value; remove => ((IOnePageClickable)PortableContext).PanCanceled -= value; }

    public bool IsPointerOver => ((IOnePageClickable)PortableContext).IsPointerOver;
    public bool IsPanning => ((IOnePageClickable)PortableContext).IsPanning;
    public OnePageModifier Modifiers => ((IOnePageClickable)PortableContext).Modifiers;
    public OnePagePointerButton MouseButtons => ((IOnePageClickable)PortableContext).MouseButtons;

    public bool WidthTracksHeight
    {
        get => ((IOnePageClickable)PortableContext).WidthTracksHeight;
        set => ((IOnePageClickable)PortableContext).WidthTracksHeight = value;
    }


    public TimeSpan LongPressDelay { get => ((IOnePageClickable)PortableContext).LongPressDelay; set => ((IOnePageClickable)PortableContext).LongPressDelay = value; }
    public Enum Glyph 
    { 
        get => ((IOnePageClickable)PortableContext).Glyph;
        set => ((IOnePageClickable)PortableContext).Glyph = value; 
    }

    private void AttachClickable(IOnePagePortableContext portable)
    {
        if (portable is not IOnePageClickable)
            throw new ArgumentException("The portable peer must implement IOnePageClickable.", nameof(portable));

        if ((this is IOnePageClickableSource) != (portable is IOnePageClickableSource))
            throw new ArgumentException("The control and portable peer must agree on sink routing.", nameof(portable));

        PCI.Attach(portable);
    }

    private void InitializeButton()
    {
        _button.Text = Text;
        _button.FontSize = FontSize;
#if ANDROID || WINDOWS
        // The outer control captures input so a pan release cannot activate the button.
        _button.InputTransparent = true;
#endif
        _button.Clicked += async (_, _) => await PerformNativeActivationAsync();
        Content = _button;
    }

    private void InitializeSurface()
    {
        BackgroundColor = Colors.Transparent;
        SizeChanged += (_, _) => ApplyWidthTracking();
        InitializeInput();
    }

    private double? _widthBeforeTracking;

    private void ApplyWidthTracking()
    {
        if (!WidthTracksHeight)
        {
            if (_widthBeforeTracking is double width)
            {
                _widthBeforeTracking = null;
                WidthRequest = width;
            }
        }
        else if (Height > 0)
        {
            _widthBeforeTracking ??= WidthRequest;
            if (WidthRequest != Height)
                WidthRequest = Height;
        }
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
        if (e is PortablePropertyChangedEventArgs)
        {
            switch (e.PropertyName)
            {
                case nameof(WidthTracksHeight):
                    ApplyWidthTracking();
                    break;
                case nameof(Glyph) when _button is not null:
                    // _button.FontFamily = FontFamily;
                    break;
            }
        }

        PCI.OnPropertyChanged(sender, e);
    }

    /// <summary>
    /// Publishes PCI independently of the inherited native notification event.
    /// </summary>
    public new event PropertyChangedEventHandler? PropertyChanged;

    void IMauiPropertyChangedInterop.PublishPropertyChanged(PropertyChangeNotification notification) =>
        PropertyChanged?.Invoke(notification.Sender, notification.Args);
}

