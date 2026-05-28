using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Yaroshevich.Domain.Abstractions;
using Yaroshevich.Domain.Entities;
using Yaroshevich.Persistence.Data;

namespace Yaroshevich.Persistence.Repositories
{
    public class EfUnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        private readonly Lazy<IRepository<Author>> _authorRepository;
        private readonly Lazy<IRepository<Book>> _bookRepository;

        public EfUnitOfWork(AppDbContext context)
        {
            _context = context;

            _authorRepository = new Lazy<IRepository<Author>>(() => new EfRepository<Author>(context));

            _bookRepository = new Lazy<IRepository<Book>>(() => new EfRepository<Book>(context));
        }
        public IRepository<Author> AuthorRepository { get => _authorRepository.Value; }
        public IRepository<Book> BookRepository { get => _bookRepository.Value; }
        public async Task SaveAllAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task DeleteDataBaseAsync()
        {
            await _context.Database.EnsureDeletedAsync();
        }
        public async Task CreateDataBaseAsync()
        {
            await _context.Database.EnsureCreatedAsync();
        }
    }
}
