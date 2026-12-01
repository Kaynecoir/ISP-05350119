using ISP_IPR_2.Application.Interfaces;
using MediatR;

namespace ISP_IPR_2.Application.Books.Commands;

public record DeleteBookCommand(int Id) : IRequest<bool>;

public class DeleteBookCommandHandler(IUnitOfWork uow) : IRequestHandler<DeleteBookCommand, bool>
{
    public async Task<bool> Handle(DeleteBookCommand request, CancellationToken ct)
    {
        var book = await uow.Books.GetByIdAsync(request.Id);
        if (book == null) return false;

        uow.Books.Delete(book);
        await uow.SaveChangesAsync();
        return true;
    }
}