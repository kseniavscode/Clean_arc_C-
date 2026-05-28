using System;
using System.Collections.Generic;
using System.Text;
using Yaroshevich.Domain.Abstractions;
using Yaroshevich.Domain.Entities;
using Yaroshevich.Persistence.Data;

namespace Yaroshevich.Persistence.Repositories
{
    public class FakeUnitOfWork : IUnitOfWork
    {
        private readonly Lazy<IRepository<Author>> _authorRepository;
        private readonly Lazy<IRepository<Book>> _bookRepository;

        public FakeUnitOfWork()
        {
            _authorRepository = new Lazy<IRepository<Author>>(() => new FakeAuthorRepository());

            _bookRepository = new Lazy<IRepository<Book>>(() => new FakeBookRepository());
        }
        public IRepository<Author> AuthorRepository { get => _authorRepository.Value; }
        public IRepository<Book> BookRepository { get => _bookRepository.Value; }
        public Task SaveAllAsync() => Task.CompletedTask;
        public Task DeleteDataBaseAsync() => Task.CompletedTask;
        public Task CreateDataBaseAsync() => Task.CompletedTask;
    }
}
