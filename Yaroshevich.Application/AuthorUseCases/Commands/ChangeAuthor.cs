using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace Yaroshevich.Application.AuthorUseCases.Commands
{
    public static class ChangeAuthor
    {
        public sealed record class Command(int id, string firstName, string lastName, string publishingHouse, string country) : IRequest<Author> { }

        public class CommandHandle(IUnitOfWork unitOfWork) : IRequestHandler<Command, Author>
        {
            public async Task<Author> Handle(Command command, CancellationToken cancellationToken)
            {
                var author = await unitOfWork.AuthorRepository.FirstOrDefaultAsync(x => x.Id == command.id, cancellationToken);

                author.Update(command.firstName, command.lastName, command.publishingHouse, command.country);

                await unitOfWork.AuthorRepository.UpdateAsync(author, cancellationToken);

                await unitOfWork.SaveAllAsync();

                return author;
            }
        }
    }
}
