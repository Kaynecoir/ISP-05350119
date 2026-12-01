using ISP_IPR_2.Application.Interfaces;
using ISP_IPR_2.Domain;
using MediatR;

namespace ISP_IPR_2.Application.Books.Commands;

public record CreateOrUpdateBookCommand(Book Book) : IRequest<int>;

public class CreateOrUpdateBookCommandHandler(IUnitOfWork uow) : IRequestHandler<CreateOrUpdateBookCommand, int>
{
    public async Task<int> Handle(CreateOrUpdateBookCommand request, CancellationToken ct)
    {
        if (request.Book.Id == 0)
            await uow.Books.AddAsync(request.Book);
        else
            uow.Books.Update(request.Book);

        await uow.SaveChangesAsync();
        return request.Book.Id;
    }
}