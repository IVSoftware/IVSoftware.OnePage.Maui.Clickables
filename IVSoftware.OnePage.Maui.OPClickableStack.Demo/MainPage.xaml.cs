using IVSoftware.OnePage.Maui.OPClickableStack.Demo.OnePage;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            CommandStack.Configure<AddEditDeleteMore>();
        }
    }
}