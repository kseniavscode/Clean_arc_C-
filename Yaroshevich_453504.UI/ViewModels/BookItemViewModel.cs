using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Yaroshevich_453504.UI.ViewModels
{
    public partial class BookItemViewModel : ObservableObject
    {
        [ObservableProperty] private Book _book;
        public int Id => _book.Id;

        public BookItemViewModel(Book book) => _book = book;

        public void Update(Book newBook)
        {
            this.Book = newBook;
            OnPropertyChanged(nameof(this.Book));
        }
    }

}
