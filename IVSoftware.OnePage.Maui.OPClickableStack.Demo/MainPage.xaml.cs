using IVSoftware.OnePage.Portable.Demo.ClickableStack;
using IVSoftware.OnePage.Portable.Mappable;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            Framework.Model.Add(ModalStack.XOP);
            Framework.Model.Add(CommandStack.XOP);
            Framework.Model.Add(DemoStack.XOP);
        }
        new MainPageBindingContext BindingContext => (MainPageBindingContext)base.BindingContext;
    }
}