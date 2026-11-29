#if !ANDROID && !WINDOWS
namespace IVSoftware.OnePage.Maui.Clickables;

public partial class OPClickable
{
    private TapGestureRecognizer? _nativeTap;

    partial void AttachNativeInput()
    {
        // The composed MAUI Button supplies its own native activation.
        if (ReferenceEquals(Content, _button) || _nativeTap is not null)
            return;

        _nativeTap = new TapGestureRecognizer();
        _nativeTap.Tapped += OnNativeTapped;
        GestureRecognizers.Add(_nativeTap);
    }

    partial void DetachNativeInput()
    {
        if (_nativeTap is null)
            return;

        _nativeTap.Tapped -= OnNativeTapped;
        GestureRecognizers.Remove(_nativeTap);
        _nativeTap = null;
    }

    private async void OnNativeTapped(object? sender, TappedEventArgs e) =>
        await PerformNativeActivationAsync();
}
#endif
