using System;
using App.DTOs.Books;
using App.DTOs.Authors; 
using Domain.Entities;
using Infra.Data;
using Mapster;
using App.Interfaces.IAuthor;
using Microsoft.EntityFrameworkCore;
namespace Infra.Repositories;

public class AuthorRepository :IAuthorRepository
{
    private readonly AppDbContext _dbContext;

    public AuthorRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAuthor(Author author)
    {
           await _dbContext.Authors.AddAsync(author);
           // await _dbContext.SaveChangesAsync();
    }

    public void DeleteAuthor(Author author)
    {
        _dbContext.Authors.Remove(author);
    }

    public async Task<IEnumerable<AuthorDto>> GetAllAuthors(int PageNum, int PageSize)
    {
        IEnumerable<AuthorDto> data = new List<AuthorDto>();
        
            data = await _dbContext.Authors
                       .ProjectToType<AuthorDto>().AsNoTracking()
                       .Skip((PageNum - 1) * PageSize).Take(PageSize)
                       .ToListAsync();

            //  data = await _dbContext.Books.AsNoTracking()
            //         .Skip((PageNum - 1) * PageSize).Take(PageSize).ToListAsync();
    
            return data;

    }

    public async Task<Author?> GetAuthorById(int Id)
    {
       return  await _dbContext.Authors.Include(x=>x.Books).FirstOrDefaultAsync(x=>x.Id==Id);
    }


    public void UpdateAuthor(Author author)
    {
        _dbContext.Authors.Update(author);
    }    
}
