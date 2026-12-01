using ISP_IPR_2.Application.Interfaces;
using ISP_IPR_2.Domain;
using MediatR;

namespace ISP_IPR_2.Application.Authors.Queries;

public record GetAuthorDetailsQuery(int Id) : IRequest<Author?>;

public class GetAuthorDetailsQueryHandler(IUnitOfWork uow) : IRequestHandler<GetAuthorDetailsQuery, Author?>
{
    public async Task<Author?> Handle(GetAuthorDetailsQuery request, CancellationToken ct) =>
        await uow.GetAuthorWithBooksAsync(request.Id);
}