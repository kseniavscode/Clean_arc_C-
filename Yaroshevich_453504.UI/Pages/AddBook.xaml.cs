using Yaroshevich_453504.UI.ViewModels;

namespace Yaroshevich_453504.UI.Pages;

public partial class AddBook : ContentPage
{
	public AddBook(AddBookViewModel addBookViewModel)
	{
		InitializeComponent();
		BindingContext = addBookViewModel;
	}
}