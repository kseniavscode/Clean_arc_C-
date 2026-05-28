using System;
using System.Collections.Generic;
using System.Text;

namespace Yaroshevich.Application.BookUseCases.Commands
{
    public static class ChangeBook
    {
        public sealed record class Command(int id, string name, int countOfPages, double rating, int authorId, GenreOfBook genreOfBook) : IRequest<Book> { }

        public class CommandHandle(IUnitOfWork unitOfWork) : IRequestHandler<Command, Book>
        {
            public async Task<Book> Handle(Command command, CancellationToken cancellationToken)
            {
                var book = await unitOfWork.BookRepository.FirstOrDefaultAsync(x => x.Id == command.id, cancellationToken);

                book.Update(new BasicInfo(command.name, command.countOfPages), command.rating, command.authorId, command.genreOfBook);

                await unitOfWork.BookRepository.UpdateAsync(book, cancellationToken);

                await unitOfWork.SaveAllAsync();

                return book;
            }
        }
    }
}
