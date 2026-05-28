using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Yaroshevich.Application.BookUseCases.Commands;
using Yaroshevich.Application.AuthorUseCases.Queries;

namespace Yaroshevich_453504.UI.ViewModels
{
    [QueryProperty(nameof(SelectedAuthor), "Author")]
    public partial class AddBookViewModel : ObservableValidator
    {
        private readonly IMediator _mediator;

        public AddBookViewModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        [ObservableProperty]
        [Required(ErrorMessage = "Title is required")]
        [MinLength(2, ErrorMessage = "Title is too short")]
        public string name;

        [ObservableProperty]
        [Range(1, 10000, ErrorMessage = "Strange count of pages")]
        public int? countOfPages;

        [ObservableProperty]
        [Range(0, 10, ErrorMessage = "Strange rating")]
        public double? rating;

        [ObservableProperty] 
        Author selectedAuthor;
        [ObservableProperty] 
        public GenreOfBook genreOfBook;

        public List<GenreOfBook> Genres => Enum.GetValues(typeof(GenreOfBook))
                                           .Cast<GenreOfBook>()
                                           .ToList();

        [RelayCommand]
        async Task AddBook()
        {
            ValidateAllProperties();

            if (HasErrors)
            {
                var errorMessages = GetErrors().Select(e => e.ErrorMessage);
                await Shell.Current.DisplayAlert("Error", string.Join("\n", errorMessages), "OK");
                return;
            }
            var book = await _mediator.Send(new AddBookToSelectedAuthor.Command(name, countOfPages.Value, rating.Value, SelectedAuthor.Id, genreOfBook));

            var author = await _mediator.Send(new GetAuthorById.Query(SelectedAuthor.Id));

            var par = new Dictionary<string, object>
            {
                {"Book", book }, {"Author", author}, {"Changes", true}
            };

            await Shell.Current.GoToAsync("..", par);

            SelectedAuthor = null;

        }
    }
}
