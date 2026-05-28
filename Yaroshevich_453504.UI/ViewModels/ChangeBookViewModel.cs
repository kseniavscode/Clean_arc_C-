using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Yaroshevich.Application.AuthorUseCases.Queries;
using Yaroshevich.Application.BookUseCases.Commands;
using Yaroshevich.FileAccess.Abstractions;

namespace Yaroshevich_453504.UI.ViewModels
{
    [QueryProperty(nameof(SelectedBook), "Book")]
    [QueryProperty(nameof(SelectedAuthor), "Author")]
    public partial class ChangeBookViewModel : ObservableValidator
    {
        private readonly IMediator _mediator;
        private readonly IFileService _fileService;

        public ChangeBookViewModel(IMediator mediator, IFileService fileService)
        {
            _mediator = mediator;
            _fileService = fileService;
            LoadAuthors();
        }
        


        partial void OnSelectedBookChanged(Book value)
        {
            if (value == null) return;

            Name = value.BookInfo.BookName;
            CountPages = value.BookInfo.CountPages;
            Rating = value.Rating;
            GenreOfBook = value.GenreOfBook;

            UpdateImage();
        }

        private void UpdateImage()
        {
            var fileName = $"{SelectedBook.Id}.jpg";

            if (_fileService.ImageExists(fileName))
            {
                var path = _fileService.GetImagePath(fileName);
                var bytes = File.ReadAllBytes(path);
                BookImage = ImageSource.FromStream(() => new MemoryStream(bytes));
            }
            else
            {
                BookImage = ImageSource.FromFile("dotnet_bot.png");
            }
        }

        [ObservableProperty]
        private ImageSource bookImage;

        [ObservableProperty]
        private Book selectedBook;

        [ObservableProperty]
        Author selectedAuthor;

        partial void OnSelectedAuthorChanged(Author value)
        {
            if(value == null) return;
        }

        [ObservableProperty]
        [Required(ErrorMessage = "Title is required")]
        [MinLength(2, ErrorMessage = "Title is too short")]
        private string name;

        [ObservableProperty]
        [Range(1, 10000, ErrorMessage = "Strange count of pages")]
        private int countPages;

        [ObservableProperty]
        [Range(0, 10, ErrorMessage = "Strange rating")]
        private double rating;

        [ObservableProperty]
        private GenreOfBook genreOfBook;


        public List<GenreOfBook> Genres => Enum.GetValues(typeof(GenreOfBook)).Cast<GenreOfBook>().ToList();
        public ObservableCollection<Author> Authors { get; set; } = new ObservableCollection<Author>();

        [RelayCommand]
        async Task LoadAuthors()
        {
            var authors = await _mediator.Send(new GetAllAuthor.Request());
            Authors.Clear();
            foreach (var author in authors)
            {
                Authors.Add(author);
            }


        }


        [RelayCommand]
        async Task ChangeImage()
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select Book Cover",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                using var stream = await result.OpenReadAsync();
                await _fileService.SaveImageAsync(stream, $"{SelectedBook.Id}.jpg");

                BookImage = null;
                UpdateImage();
            }


        }

        [RelayCommand]
        async Task SaveChangesBook()
        {
            var update = await _mediator.Send(new ChangeBook.Command(SelectedBook.Id, Name, CountPages, Rating, SelectedAuthor.Id, this.GenreOfBook));
            SelectedAuthor = await _mediator.Send(new GetAuthorById.Query(SelectedAuthor.Id));

            var par = new Dictionary<string, object>
            {
                {"Book", update }, {"Author", SelectedAuthor}, {"Changes", true}
            };
            await Shell.Current.GoToAsync("..", par);

            SelectedBook = null;
            SelectedAuthor = null;
        }
    }
}
