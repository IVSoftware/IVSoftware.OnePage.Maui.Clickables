using IVSoftware.OnePage.Maui.Mappable.Util;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using Microsoft.Maui.Controls;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Maui.Clickables;

/* using IVSoftware.OnePage.Maui;
using IVSoftware.OnePage.Maui.Mappable.Util;
using IVSoftware.OnePage.Portable;
using IVSoftware.Portable.Xml.Linq;
using Microsoft.Maui.Controls;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
*/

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

    public event EventHandler? LongPressed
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

    public event EventHandler<OnePagePointerEventArgs>? PointerEntered
    {
        add
        {
            PortableContext.PointerEntered += value;
        }

        remove
        {
            PortableContext.PointerEntered -= value;
        }
    }

    public event EventHandler<OnePagePointerEventArgs>? PointerMoved
    {
        add
        {
            PortableContext.PointerMoved += value;
        }

        remove
        {
            PortableContext.PointerMoved -= value;
        }
    }

    public event EventHandler<OnePagePointerEventArgs>? PointerExited
    {
        add
        {
            PortableContext.PointerExited += value;
        }

        remove
        {
            PortableContext.PointerExited -= value;
        }
    }

    public event EventHandler<OnePagePointerEventArgs>? PointerProximityChanged
    {
        add
        {
            PortableContext.PointerProximityChanged += value;
        }

        remove
        {
            PortableContext.PointerProximityChanged -= value;
        }
    }

    public event EventHandler<OnePagePanEventArgs>? PanStarted
    {
        add
        {
            PortableContext.PanStarted += value;
        }

        remove
        {
            PortableContext.PanStarted -= value;
        }
    }

    public event EventHandler<OnePagePanEventArgs>? PanUpdated
    {
        add
        {
            PortableContext.PanUpdated += value;
        }

        remove
        {
            PortableContext.PanUpdated -= value;
        }
    }

    public event EventHandler<OnePagePanEventArgs>? PanCompleted
    {
        add
        {
            PortableContext.PanCompleted += value;
        }

        remove
        {
            PortableContext.PanCompleted -= value;
        }
    }

    public event EventHandler<OnePagePanEventArgs>? PanCanceled
    {
        add
        {
            PortableContext.PanCanceled += value;
        }

        remove
        {
            PortableContext.PanCanceled -= value;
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
            if (!Equals(_portableContext, value))
            {
                _portableContext = value;
                PCI.Attach(((IOnePagePlatformContext)this).PortableContext);
                OnPropertyChanged();
            }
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
    public bool WidthTracksHeight { get => PortableContext.WidthTracksHeight; set => PortableContext.WidthTracksHeight = value; }

    public OnePageModifier Modifiers => PortableContext.Modifiers;

    public OnePagePointerButton PointerButtons => PortableContext.PointerButtons;

    public Enum Glyph 
    { 
        get => PortableContext.Glyph;
        set => PortableContext.Glyph = value; 
    }

    IOnePagePortableContext IOnePageMappable.PortableContext => PortableContext.PortableContext;

    IOnePagePlatformContext? IOnePageMappable.PlatformContext => PortableContext.PlatformContext;

    /// <summary>
    /// Enters a raw local notification through the composed PCI boundary.
    /// </summary>
    protected new virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PCI.OnPropertyChanged(propertyName);

    /// <summary>
    /// Projects component-specific values in overrides, then completes PCI through base.
    /// </summary>
    protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) =>
        PCI.OnPropertyChanged(sender, e);

    /// <summary>
    /// Publishes PCI independently of the inherited native notification event.
    /// </summary>
    public new event PropertyChangedEventHandler? PropertyChanged;

    void IMauiPropertyChangedInterop.PublishPropertyChanged(PropertyChangeNotification notification)
    {
        PropertyChanged?.Invoke(notification.Sender, notification.Args);
    }

    public Task PerformClickableEvent(object? sender, ClickableEventArgs e)
    {
        return PortableContext.PerformClickableEvent(sender, e);
    }
}

