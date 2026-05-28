using Yaroshevich_453504.UI.ViewModels;

namespace Yaroshevich_453504.UI.Pages;

public partial class AddAuthor : ContentPage
{
	public AddAuthor(AddAuthorViewModel addAuthorViewModel)
	{
		InitializeComponent();
		BindingContext = addAuthorViewModel;
	}
}