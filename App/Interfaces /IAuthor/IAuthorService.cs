using System;
using App.DTOs.Authors;

namespace App.Interfaces.IAuthor;

public interface IAuthorService
{
    Task<IEnumerable<AuthorDto>> GetAllAuthor(int PageNum,int PageSize);
    
    Task<AuthorDto?> GetAuthorById(int Id);
    
    Task<AuthorDto> AddAuthor(CreateAuthorDto dto);
    
    Task<bool> DeleteAuthor(int Id);
    
    Task<AuthorDto?> UpdateAuthor(
        int id,
        UpdateAuthorDto dto);
}
