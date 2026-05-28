using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Maui.ApplicationModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics.Metrics;
using System.Text;
using Yaroshevich.Application.AuthorUseCases.Queries;
using Yaroshevich.Application.AuthorUseCases.Commands;
using Yaroshevich.Application.BookUseCases.Commands;
using Yaroshevich.FileAccess.Abstractions;
using Yaroshevich.FileAccess.Services;
using Yaroshevich_453504.UI.Pages;


namespace Yaroshevich_453504.UI.ViewModels
{
    [QueryProperty(nameof(SelectedBook), "Book")]
    [QueryProperty(nameof(SelectedAuthor), "Author")]
    [QueryProperty(nameof(Changes), "Changes")]
    public partial class BookDetailsViewModel : ObservableValidator
    {
        private readonly IMediator _mediator;
        private readonly IFileService _fileService;

        public BookDetailsViewModel(IMediator mediator, IFileService fileService)
        {
            _mediator = mediator;
            _fileService = fileService;
        }

        [ObservableProperty]
        private Book selectedBook;

        [ObservableProperty]
        Author selectedAuthor;

        [ObservableProperty]
        private bool changes;

        partial void OnChangesChanged(bool changes)
        {
            if (changes)
            {
                OnPropertyChanged(string.Empty);
                Changes = false;
            }
            
        }
        partial void OnSelectedAuthorChanged(Author value)
        {
            if (value == null) return;
        }
        partial void OnSelectedBookChanged(Book value)
        {
            if (value == null) return;
        }

        [RelayCommand]
        async Task GoAway()
        {
            SelectedAuthor = await _mediator.Send(new GetAuthorById.Query(SelectedAuthor.Id));

            

            var par = new Dictionary<string, object>
            {
                {"Book", SelectedBook }, {"Author", SelectedAuthor}, {"Changes", true}
            };
            await Shell.Current.GoToAsync("..", par);
            SelectedBook = null;
            SelectedAuthor = null;
        }

        [RelayCommand]
        async Task EditBook()
        {
            var par = new Dictionary<string, object>
            {
                {"Book", SelectedBook }, {"Author", SelectedAuthor}
            };
            await Shell.Current.GoToAsync("ChangeBookPage", par);
            SelectedBook = null;
            SelectedAuthor = null;
        }

        [RelayCommand]
        async Task DeleteBook()
        {
            bool answer = await Shell.Current.DisplayAlert("Question", $"Do you really wanna delete a book - :{SelectedBook.BookInfo.BookName}: ?", "Yes", "No");

            if (answer)
            {
                await _mediator.Send(new DeleteBook.Command(SelectedBook.Id));

                string fileName = $"{SelectedBook.Id}.jpg";
                if (_fileService.ImageExists(fileName))
                {
                    _fileService.DeleteImage(fileName);
                }
            }

            var par = new Dictionary<string, object>
            {
                {"Author", SelectedAuthor}, {"Changes", true}
            };
            await Shell.Current.GoToAsync("..", par);

            SelectedBook = null;
            SelectedAuthor = null;

        }

    }
}
