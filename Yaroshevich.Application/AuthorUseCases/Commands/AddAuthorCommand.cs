using System;
using System.Collections.Generic;
using System.Text;

namespace Yaroshevich.Application.AuthorUseCases.Commands
{
    public static class AddAuthor
    {
        public sealed record class Command(string firstName, string lastName, string country, string publishingHouse) : IRequest<Author> { }

        public class CommandHandle(IUnitOfWork unitOfWork) : IRequestHandler<Command, Author>
        {
            public async Task<Author> Handle(Command command, CancellationToken cancellation)
            {
                var author = new Author(command.firstName, command.lastName, command.country, command.publishingHouse); 

                await unitOfWork.AuthorRepository.AddAsync(author, cancellation);

                await unitOfWork.SaveAllAsync();
                return author;
            }
        }
    }
}
