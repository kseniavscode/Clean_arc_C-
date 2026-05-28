using Yaroshevich_453504.UI.ViewModels;

namespace Yaroshevich_453504.UI.Pages;

public partial class Authors : ContentPage
{
	public Authors(AuthorsViewModel authorsViewModel)
	{
        InitializeComponent();
		BindingContext = authorsViewModel;

	}

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is AuthorsViewModel vm)
        {
            vm.UpdateAuthorsListCommand.Execute(null);
        }
    }



}