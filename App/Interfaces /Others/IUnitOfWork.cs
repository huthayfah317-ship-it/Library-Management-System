using System; 
using App.Interfaces.IBook; 
using App.Interfaces.IAuthor; 

namespace App.Interfaces.Others;

public interface IUnitOfWork : IDisposable
{
    IBookRepository Books { get; }

    IAuthorRepository Authors { get; }

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}