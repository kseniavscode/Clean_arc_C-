using Yaroshevich_453504.UI.ViewModels;

namespace Yaroshevich_453504.UI.Pages;

public partial class ChangeBookPage : ContentPage
{
	public ChangeBookPage(ChangeBookViewModel changeBookViewModel)
	{
		InitializeComponent();
		BindingContext = changeBookViewModel;
	}
}