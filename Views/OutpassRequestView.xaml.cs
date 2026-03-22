using PApp.ViewModels;

namespace PApp.Views
{
    public partial class OutpassRequestView : ContentPage
    {
        public OutpassRequestView(OutpassRequestViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}