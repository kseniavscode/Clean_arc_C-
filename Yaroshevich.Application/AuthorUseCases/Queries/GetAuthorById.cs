using System;
using System.Collections.Generic;
using System.Text;

namespace Yaroshevich.Application.AuthorUseCases.Queries
{
    public static class GetAuthorById
    {
        public sealed record class Query(int id) : IRequest<Author> { }
        public class QueryHandle(IUnitOfWork unitOfWork) : IRequestHandler<Query, Author>
        {
            public async Task<Author> Handle(Query request, CancellationToken cancellationToken)
            {
                return await unitOfWork.AuthorRepository.FirstOrDefaultAsync(x => x.Id == request.id, cancellationToken);

            }
        }
    }
}
