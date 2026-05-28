using System;
using System.Collections.Generic;
using System.Text;

namespace Yaroshevich.Application.AuthorUseCases.Queries;

public static class GetAllAuthor
{
    public sealed record class Request() : IRequest<IEnumerable<Author>> { }

    public class AuthorHandle(IUnitOfWork unitOfWork) : IRequestHandler<Request, IEnumerable<Author>>
    {
        public async Task<IEnumerable<Author>> Handle(Request request, CancellationToken cancellation)
        {
            return await unitOfWork.AuthorRepository.ListAllAsync(cancellation);
        }
    }

}