using ISP_IPR_2.Application.Interfaces;
using MediatR;

namespace ISP_IPR_2.Application.Authors.Commands;

public record DeleteAuthorCommand(int Id) : IRequest<bool>;

public class DeleteAuthorCommandHandler(IUnitOfWork uow) : IRequestHandler<DeleteAuthorCommand, bool>
{
    public async Task<bool> Handle(DeleteAuthorCommand request, CancellationToken ct)
    {
        var author = await uow.Authors.GetByIdAsync(request.Id);
        if (author == null) return false;

        uow.Authors.Delete(author); // Каскадное удаление книг настроено в OnModelCreating
        await uow.SaveChangesAsync();
        return true;
        // Для защиты: "Каскадное удаление настроено в AppDbContext, поэтому книги удалятся автоматически."
    }
}