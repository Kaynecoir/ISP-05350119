using ISP_IPR_2.Application.Interfaces;
using ISP_IPR_2.Domain;
using MediatR;

namespace ISP_IPR_2.Application.Authors.Commands;

public record CreateOrUpdateAuthorCommand(Author Author) : IRequest<int>;

public class CreateOrUpdateAuthorCommandHandler(IUnitOfWork uow) : IRequestHandler<CreateOrUpdateAuthorCommand, int>
{
    public async Task<int> Handle(CreateOrUpdateAuthorCommand request, CancellationToken ct)
    {
        if (request.Author.Id == 0)
            await uow.Authors.AddAsync(request.Author);
        else
            uow.Authors.Update(request.Author);

        await uow.SaveChangesAsync();
        return request.Author.Id;
        // Для защиты: "Если Id=0, это создание (Add), иначе обновление (Update). SaveChanges сохраняет всё."
    }
}