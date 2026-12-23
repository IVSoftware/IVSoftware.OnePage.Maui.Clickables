#if IOS || MACCATALYST
using UIKit;

namespace IVSoftware.OnePage.Maui.Clickables;

partial class OPMenuDrawer
{
    private bool _applePresentationParked;

    /// <summary>
    /// Retains layout offscreen while native edge recognition remains attached to DeckHost.
    /// </summary>
    private void InitializeAppleClosedPresentation()
    {
        _applePresentationParked = !IsPresented;
        SizeChanged += (_, _) => UpdateAppleParkedPosition();
        HandlerChanged += (_, _) => UpdateAppleParkedPosition();
        if (_applePresentationParked) ParkAppleClosedPresentation(PresentationId);
    }

    /// <summary>
    /// Restores the covering container before the existing panel and shield animation starts.
    /// </summary>
    private void PrepareAppleDrawerPresentation()
    {
        _applePresentationParked = false;
        base.TranslationX = 0;
    }

    /// <summary>
    /// Parks the complete overlay only after the matching presentation has finished closing.
    /// </summary>
    private void ParkAppleClosedPresentation(long presentationId)
    {
        if (IsPresented || presentationId != PresentationId) return;
        _applePresentationParked = true;
        _dimmer.IsVisible = false;
        _dimmer.Opacity = 0;
        UpdateAppleParkedPosition();
    }

    /// <summary>
    /// Keeps the whole closed container outside the window after attachment or resizing.
    /// </summary>
    private void UpdateAppleParkedPosition()
    {
        if (!_applePresentationParked || IsPresented) return;

        var extent = Math.Max(0, Width);
        if (_appleGestureHost is { } host)
            extent = Math.Max(extent, (double)(host.Window?.Bounds.Width ?? host.Bounds.Width));
        if (Handler?.PlatformView is UIView native)
            extent = Math.Max(extent, (double)(native.Window?.Bounds.Width ?? native.Bounds.Width));
        // Layout may not have supplied bounds on the first handler attachment.
        if (extent <= 0) extent = (double)UIScreen.MainScreen.Bounds.Width;
        base.TranslationX = -extent;
    }
}
#endif
