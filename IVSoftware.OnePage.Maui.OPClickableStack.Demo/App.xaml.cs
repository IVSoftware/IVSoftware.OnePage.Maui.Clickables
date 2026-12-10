using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Microsoft.Extensions.DependencyInjection;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}