using System;
using System.Collections.Generic;
using System.Text;

namespace Yaroshevich.Application.BookUseCases.Commands
{
    public static class AddBookToSelectedAuthor
    {
        public sealed record class Command(string name, int countOfPages, double rating, int authorId, GenreOfBook genreOfBook) : IRequest<Book> { }

        public class CommandHandle(IUnitOfWork unitOfWork) : IRequestHandler<Command, Book>
        {
            public async Task<Book> Handle(Command command, CancellationToken cancellationToken)
            {
                var book = new Book(new BasicInfo(command.name, command.countOfPages), command.rating, command.authorId, command.genreOfBook);

                await unitOfWork.BookRepository.AddAsync(book, cancellationToken);
                await unitOfWork.SaveAllAsync();

                return book;
            }
        }
    }
}
