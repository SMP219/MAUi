using PApp.ViewModels;

namespace PApp.Views;

public partial class FacultyView : ContentPage
{
	public FacultyView(FacultyViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}