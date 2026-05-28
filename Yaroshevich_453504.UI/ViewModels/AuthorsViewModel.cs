using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Yaroshevich.Application.AuthorUseCases.Queries;
using Yaroshevich.Application.BookUseCases.Queries;
using Yaroshevich.Domain.Entities;
using Yaroshevich_453504.UI.Pages;

namespace Yaroshevich_453504.UI.ViewModels
{
    [QueryProperty(nameof(SelectedBook), "Book")]
    [QueryProperty(nameof(SelectedAuthor), "Author")]
    [QueryProperty(nameof(Changes), "Changes")]
    public partial class AuthorsViewModel : ObservableObject
    {
        private readonly IMediator _mediatr;

        public AuthorsViewModel(IMediator mediatr)
        {
            _mediatr = mediatr;
        }

        [RelayCommand]
        public async Task RefreshState()
        {
            await GetAuthors();
        }


        public ObservableCollection<Author> Authors { get; set; } = new();
        public ObservableCollection<BookItemViewModel> Books { get; set; } = new();


        [ObservableProperty]
        private Author? selectedAuthor;
        [ObservableProperty]
        private Book? selectedBook;
        [ObservableProperty]
        private bool changes;

        partial void OnChangesChanged(bool value)
        {
            if (value)
            {
                _ = GetAuthors();
            }
        }

        [RelayCommand]
        async Task UpdateAuthorsList() => await GetAuthors();
        [RelayCommand]
        async Task UpdateBooksList() => await GetBooks();

        [RelayCommand]
        async Task ShowDetails(BookItemViewModel book) => await GoToDetailsPage(book.Book);

        [RelayCommand]
        async Task GoToPageAddAuthor()
        {
            await Shell.Current.GoToAsync("AddAuthor");
            Changes = false;
            SelectedAuthor = null;
        }

        [RelayCommand]
        async Task GoToPageAddBook()
        {
            if (SelectedAuthor == null) return;

            var author = new Dictionary<string, object>
            {
                {"Author", SelectedAuthor}
            };

            await Shell.Current.GoToAsync("AddBook", author);
            Changes = false;
            SelectedAuthor = null;
        }


        public async Task GetAuthors()
        {

            var authors = await _mediatr.Send(new GetAllAuthor.Request());
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                var currentId = SelectedAuthor?.Id;
                Authors.Clear();
                foreach (var author in authors)
                {
                    Authors.Add(author);
                }
                if (currentId.HasValue)
                {
                    SelectedAuthor = Authors.FirstOrDefault(a => a.Id == currentId);

                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        await GetBooks();
                    });
                }
            }
            );
        }

        public async Task GetBooks()
        {
            if (SelectedAuthor == null) return;
            var books_i = await _mediatr.Send(new GetBooksByAuthorRequest(SelectedAuthor.Id));
            var books = books_i.OrderBy(x => x.Id).ToList();
            

            

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                
                if (SelectedBook != null)
                {
                    var book = Books.FirstOrDefault(x => x.Id == SelectedBook.Id);
                    if (book != null)
                    {
                        book.Update(SelectedBook);
                    }
                    

                }
                Books.Clear();
                foreach (var book in books)
                {
                    Books.Add(new BookItemViewModel(book));
                }
                OnPropertyChanged(nameof(Changes));
            });


        }

        public async Task GoToDetailsPage(Book book)
        {
            var dic = new Dictionary<string, object>
            {
                {"Book", book }, {"Author", SelectedAuthor}, {"Changes", false}
            };
            
            await Shell.Current.GoToAsync(nameof(BookDetails), dic);
            Changes = false;

        }

    }
}
