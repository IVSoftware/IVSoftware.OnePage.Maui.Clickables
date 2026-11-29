using IVSoftware.OnePage.Portable;

namespace IVSoftware.OnePage.Maui.Clickables;

/// <summary>
/// Adds model sink routing to the MAUI clickable.
/// </summary>
public class OPClickableSource : OPClickable, IOnePageClickableSource
{
    public OPClickableSource() { }

    public OPClickableSource(IOnePagePortableContext portable) : base(portable) { }
}
