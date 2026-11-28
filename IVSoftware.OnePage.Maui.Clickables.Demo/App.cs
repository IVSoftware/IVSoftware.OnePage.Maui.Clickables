namespace IVSoftware.OnePage.Maui.Clickables.Demo;

public sealed class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new MainPage()) { Title = "OnePage · Clickables Demo" };
}
