using IVSoftware.OnePage.Portable.Mappable;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            Framework.Model.Add(CommandStack.XOP);
        }
    }
}