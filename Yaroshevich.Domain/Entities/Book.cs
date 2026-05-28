using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Yaroshevich.Domain.Entities
{
    public class Book : Entity
    {

        public BasicInfo BookInfo { get; private set; }
        public double Rating { get; private set; }
        public int AuthorId { get; private set; }
        public GenreOfBook GenreOfBook { get; private set; }

        public Author Author { get; private set; }
        private Book() { }
        public Book(BasicInfo bookInfo, double rating, int authorId, GenreOfBook genreOfBook)
        {
            BookInfo = bookInfo;
            Rating = rating;
            AuthorId = authorId;
            GenreOfBook = genreOfBook;
        }

        /// <summary>
        /// Change rating of book
        /// </summary>
        /// <param name="rating">Double value of rating from 0 to 10</param>
        public void ChangeRating(double rating)
        {
            if (rating < 0 || rating > 10) return;
            Rating = rating;
        }

        /// <summary>
        /// Change the genre of the book
        /// </summary>
        /// <param name="genreOfBook">Value of the enum GenreOfBook</param>
        public void ChangeGenre(GenreOfBook genreOfBook)
        {
            GenreOfBook = genreOfBook;
        }


        public void Update(BasicInfo bookInfo, double rating, int authorId, GenreOfBook genreOfBook)
        {
            if (bookInfo.BookName == null || bookInfo.CountPages <= 0 || rating < 0 || rating > 10 || authorId <= 0) return;
            BookInfo = bookInfo;
            Rating = rating;
            AuthorId = authorId;
            GenreOfBook = genreOfBook;
        }
    }

    public sealed record BasicInfo(string BookName, int CountPages);
    public enum GenreOfBook
    {
        fantasy,
        romfantasy,
        romance,
        novel,
        thriller,
        detective
    }
}
