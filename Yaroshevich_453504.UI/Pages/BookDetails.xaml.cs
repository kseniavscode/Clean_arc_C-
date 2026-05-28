using CommunityToolkit.Mvvm.Messaging;
using Yaroshevich_453504.UI.ViewModels;

namespace Yaroshevich_453504.UI.Pages;

public partial class BookDetails : ContentPage
{
	public BookDetails(BookDetailsViewModel bookDetailsViewModel)
	{
		InitializeComponent();
		BindingContext = bookDetailsViewModel;
	}


}