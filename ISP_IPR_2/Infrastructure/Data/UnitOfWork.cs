using ISP_IPR_2.Application.Interfaces;
using ISP_IPR_2.Domain;
using ISP_IPR_2.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ISP_IPR_2.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IRepository<Author>? _authors;
    private IRepository<Book>? _books;

    public UnitOfWork(AppDbContext context) => _context = context;

    public IRepository<Author> Authors => _authors ??= new Repository<Author>(_context);
    public IRepository<Book> Books => _books ??= new Repository<Book>(_context);

    public async Task<Author?> GetAuthorWithBooksAsync(int id) =>
        await _context.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}