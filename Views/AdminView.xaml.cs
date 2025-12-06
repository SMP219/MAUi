using PApp.ViewModels;

namespace PApp.Views;

public partial class AdminView : ContentPage
{
	public AdminView(AdminViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}