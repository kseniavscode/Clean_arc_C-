using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Yaroshevich.Domain.Abstractions;
using Yaroshevich.Domain.Entities;

namespace Yaroshevich.Persistence.Repositories
{
    public class FakeAuthorRepository : IRepository<Author>
    {

        private List<Author> _authors;

        public FakeAuthorRepository()
        {
            _authors = new List<Author>()
            {
                new Author("Lia", "Arden", "Russia", "Black-White") {Id = 1},
                new Author("Irina", "Kotova", "Russia", "Exmo") {Id = 2},
            };

        }
        public async Task<Author> GetByIdAsync(int id, CancellationToken cancellationToken = default, params Expression<Func<Author, object>>[]? includesProperties)
        {

            var author = _authors.FirstOrDefault(x => x.Id == id);
            return await Task.FromResult(author);
        }


        public async Task<IReadOnlyList<Author>> ListAllAsync(CancellationToken cancellationToken = default)
        {
            return await Task.Run(() => _authors);
        }

        public async Task<IReadOnlyList<Author>> ListAsync(Expression<Func<Author, bool>>? filter, CancellationToken cancellationToken = default, params Expression<Func<Author, object>>[] includesProperties)
        {
            var data = _authors.AsQueryable();
            return data.Where(filter).ToList();
        }


        public Task AddAsync(Author entity, CancellationToken cancellationToken = default)
        {
            _authors.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Author entity, CancellationToken cancellationToken = default)
        {
            var en = _authors.FirstOrDefault(x => x.Id == entity.Id);
            if (en != null)
            {
                en.Update(entity.FirstName, entity.LastName, entity.PublishingHouse, entity.Country);
            }
            return Task.CompletedTask;
        }


        public Task DeleteAsync(Author entity, CancellationToken cancellationToken = default)
        {
            _authors.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task<Author> FirstOrDefaultAsync(Expression<Func<Author, bool>> filter, CancellationToken cancellationToken = default)
        {
            var author = _authors.FirstOrDefault(filter.Compile());
            return await Task.FromResult(author);
        }
    }


    public class FakeBookRepository : IRepository<Book>
    {
        private List<Book> _books;

        public FakeBookRepository()
        {
            _books = new List<Book>()
            {
                new Book(new BasicInfo("Gold in the dark night", 423), 9.0, 1, GenreOfBook.romfantasy) {Id = 1},
                new Book(new BasicInfo("Queen`s blood", 423), 8.7, 2, GenreOfBook.romfantasy) {Id = 2},
            };
        }
        public async Task<Book> GetByIdAsync(int id, CancellationToken cancellationToken = default, params Expression<Func<Book, object>>[]? includesProperties)
        {
            return await Task.FromResult(_books.FirstOrDefault(x => x.Id == id));
        }


        public async Task<IReadOnlyList<Book>> ListAllAsync(CancellationToken cancellationToken = default)
        {
            return await Task.Run(() => _books);
        }

        public async Task<IReadOnlyList<Book>> ListAsync(Expression<Func<Book, bool>>? filter, CancellationToken cancellationToken = default, params Expression<Func<Book, object>>[] includesProperties)
        {
            var data = _books.AsQueryable();
            return data.Where(filter).ToList();
        }


        public Task AddAsync(Book entity, CancellationToken cancellationToken = default)
        {
            _books.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Book entity, CancellationToken cancellationToken = default)
        {
            var en = _books.FirstOrDefault(x => x.Id == entity.Id);
            if (en != null)
            {
                en.Update(entity.BookInfo, entity.Rating, entity.AuthorId, entity.GenreOfBook);
            }
            return Task.CompletedTask;
        }


        public Task DeleteAsync(Book entity, CancellationToken cancellationToken = default)
        {
            _books.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task<Book> FirstOrDefaultAsync(Expression<Func<Book, bool>> filter, CancellationToken cancellationToken = default)
        {
            var book = _books.FirstOrDefault(filter.Compile());
            return await Task.FromResult(book);
        }
    }


}
