using ISP_IPR_2.Application.Interfaces;
using ISP_IPR_2.Domain;
using MediatR;

namespace ISP_IPR_2.Application.Authors.Queries;

public record GetAuthorsListQuery : IRequest<IEnumerable<Author>>;

public class GetAuthorsListQueryHandler(IUnitOfWork uow) : IRequestHandler<GetAuthorsListQuery, IEnumerable<Author>>
{
    public async Task<IEnumerable<Author>> Handle(GetAuthorsListQuery request, CancellationToken ct) =>
        await uow.Authors.GetAllAsync();
}