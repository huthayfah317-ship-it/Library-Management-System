using System; 
using App.Interfaces.Others; 
using App.Interfaces.IBook; 
using App.Interfaces.IAuthor;
using Infra.Data;
namespace Infra.Repositories; 
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IBookRepository Books { get; }

    public IAuthorRepository Authors { get; }

    public UnitOfWork(
        AppDbContext context,
        IBookRepository books,
        IAuthorRepository authors)
    {
        _context = context;
        Books = books;
        Authors = authors;
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}