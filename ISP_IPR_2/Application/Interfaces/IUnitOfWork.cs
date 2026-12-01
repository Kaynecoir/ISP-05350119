using ISP_IPR_2.Domain;

namespace ISP_IPR_2.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Author> Authors { get; }
    IRepository<Book> Books { get; }
    Task<Author?> GetAuthorWithBooksAsync(int id); // <-- ДОБАВИТЬ ЭТО
    Task<int> SaveChangesAsync();
}