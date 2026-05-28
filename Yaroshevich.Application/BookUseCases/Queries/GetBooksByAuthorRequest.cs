using System;
using System.Collections.Generic;
using System.Text;

namespace Yaroshevich.Application.BookUseCases.Queries
{
    public sealed record class GetBooksByAuthorRequest(int id) : IRequest<IEnumerable<Book>> { }

    internal class GetBooksByAuthorRequestHandle(IUnitOfWork unitOfWork) : IRequestHandler<GetBooksByAuthorRequest, IEnumerable<Book>>
    {
        public async Task<IEnumerable<Book>> Handle(GetBooksByAuthorRequest request, CancellationToken cancellationToken)
        {
            return await unitOfWork.BookRepository.ListAsync(x => x.AuthorId == request.id, cancellationToken, x => x.Author);
        }
    }
}
