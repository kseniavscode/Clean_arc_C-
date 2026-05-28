using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Yaroshevich.Application.AuthorUseCases.Commands;

namespace Yaroshevich_453504.UI.ViewModels
{
    public partial class AddAuthorViewModel : ObservableValidator
    {
        private readonly IMediator _mediator;

        public AddAuthorViewModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        [ObservableProperty]
        [Required(ErrorMessage = "First Name is required")]
        [MinLength(2, ErrorMessage = "First name is too short")]
        string firstName;

        [ObservableProperty]
        [Required(ErrorMessage = "Last Name is required")]
        [MinLength(2, ErrorMessage = "Last name is too short")]
        string lastName;

        [ObservableProperty]
        [MinLength(3, ErrorMessage = "Name of country is too short")]
        string country;

        [ObservableProperty]
        [MinLength(2, ErrorMessage = "Name of Publishing House is too short")]
        string publishingHouse;


        [RelayCommand] 
        async Task AddAuthorIn()
        {

            var author = await _mediator.Send(new AddAuthor.Command(firstName, lastName, country, publishingHouse));
            var par = new Dictionary<string, object>
            {
                {"Author", author}, {"Changes", true}
            };
            await Shell.Current.GoToAsync("..", par);
        }
        
    }
}
