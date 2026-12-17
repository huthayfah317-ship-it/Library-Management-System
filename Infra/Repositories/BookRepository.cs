using System;
using System.Linq;
using App.DTOs.Books;
using App.Interfaces.IBook;
using Domain.Entities;
using Infra.Data;
using Mapster;
using Microsoft.EntityFrameworkCore;
using App.DTOs.Others; 
namespace Infra.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _dbContext;

    public BookRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddBook(Book book)
    {
        List<Book> data = await _dbContext.Books
                    .AsNoTracking()
                    .Where(x => x.Title == book.Title && x.AuthorId == book.AuthorId).ToListAsync();

        if (data.Count!=0)
        {
            throw new Exception("change the name or the Author");
        }

        else
        {
            _dbContext.Books.AddAsync(book);
            //await _dbContext.SaveChangesAsync();
        }
    }

       public void DeleteBook(Book book)
    {
        _dbContext.Books.Remove(book);
    }

    public async Task<IEnumerable<Book>> GetAllBooks(int PageNum, int PageSize)
    {
        List<Book> data = await _dbContext.Books
                       .Include(b => b.Author)
                       .AsNoTracking()
                       .Skip((PageNum - 1) * PageSize).Take(PageSize)
                       .ToListAsync();

            //  data = await _dbContext.Books.AsNoTracking()
            //         .Skip((PageNum - 1) * PageSize).Take(PageSize).ToListAsync();

            return data;
    }

    public async Task<Book?> GetBookById(int Id)
    {
        var data = await _dbContext.Books.Include(b => b.Author).AsNoTracking().FirstOrDefaultAsync(x=>x.Id==Id);

        return data;

    }

    public void UpdateBook(Book book)
    {
        _dbContext.Books.Update(book);
    }
    
    
    public async Task<PagedResult<Book>> SearchAsync(
    SearchBookDto filter)
    {
    IQueryable<Book> query = _dbContext.Books
        .AsNoTracking()
        .Include(b => b.Author);

    // Keyword Search
    if (!string.IsNullOrWhiteSpace(filter.Keyword))
    {
        string keyword = filter.Keyword.Trim();

        query = query.Where(b =>
            b.Title.Contains(keyword) ||
            b.ISBN.Contains(keyword) ||
            b.Author.Name.Contains(keyword));
    }

    // Price Filter
    if (filter.MinPrice.HasValue)
    {
        query = query.Where(b =>
            b.Price >= filter.MinPrice.Value);
    }

    if (filter.MaxPrice.HasValue)
    {
        query = query.Where(b =>
            b.Price <= filter.MaxPrice.Value);
    }

    // Publication Year Filter
    if (filter.PublicationYear.HasValue)
    {
        query = query.Where(b =>
            b.PublicationYear == filter.PublicationYear.Value);
    }
    
    query = filter.SortBy.ToLower() switch
    {
    "title" => filter.SortDescending
        ? query.OrderByDescending(b => b.Title)
        : query.OrderBy(b => b.Title),

    "price" => filter.SortDescending
        ? query.OrderByDescending(b => b.Price)
        : query.OrderBy(b => b.Price),

    "publicationyear" => filter.SortDescending
        ? query.OrderByDescending(b => b.PublicationYear)
        : query.OrderBy(b => b.PublicationYear),

    _ => filter.SortDescending
        ? query.OrderByDescending(b => b.Id)
        : query.OrderBy(b => b.Id)
    };

    // Total Count before Pagination
    int totalCount = await query.CountAsync();

    // Pagination
    var books = await query
        .Skip((filter.PageNumber - 1) * filter.PageSize)
        .Take(filter.PageSize)
        .ToListAsync();

    return new PagedResult<Book>
    {
        Items = books,
        PageNumber = filter.PageNumber,
        PageSize = filter.PageSize,
        TotalCount = totalCount
    };
    }
}