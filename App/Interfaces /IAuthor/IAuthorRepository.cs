using System;
using App.DTOs.Authors;
using Domain.Entities;

namespace App.Interfaces.IAuthor;

public interface IAuthorRepository
{
    Task<IEnumerable<AuthorDto>> GetAllAuthors(int PageNum,int PageSize);
    
    Task<Author?> GetAuthorById(int Id);
    
    Task AddAuthor(Author author);
    
    void UpdateAuthor(Author author);

    void DeleteAuthor(Author author);
}