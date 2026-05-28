using System;
using System.Collections.Generic;
using System.Text;

namespace Yaroshevich.Application.BookUseCases.Commands
{
    public static class DeleteBook
    {
        public sealed record class Command(int id) : IRequest<Book> { }

        public class CommandHandle(IUnitOfWork unitOfWork) : IRequestHandler<Command, Book>
        {
            public async Task<Book> Handle(Command request, CancellationToken cancellationToken)
            {
                var book = await unitOfWork.BookRepository.FirstOrDefaultAsync(x => x.Id == request.id, cancellationToken);

                if (book != null)
                {
                    await unitOfWork.BookRepository.DeleteAsync(book, cancellationToken);
                    await unitOfWork.SaveAllAsync();

                }

                return book;
            }
        }
    }
}
