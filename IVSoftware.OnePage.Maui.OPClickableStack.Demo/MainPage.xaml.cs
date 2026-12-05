using IVSoftware.OnePage.Maui.OPClickableStack.Demo.OnePage;
using IVSoftware.OnePage.Portable.Mappable;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            CommandStack.Configure<CommandStackConfig>();
            Framework.Model.Add(CommandStack.XOP);
        }
    }
}