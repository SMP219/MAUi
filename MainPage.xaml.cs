using PApp.ViewModels;

namespace PApp
{
    public partial class MainPage : ContentPage
    {

        public MainPage(LoginViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}
