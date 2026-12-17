using System;
using App.DTOs.Books;
using App.DTOs.Others; 
namespace App.Interfaces.IBook;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllBooks(int PageNum,int PageSize);
    
    Task<BookDto?> GetBookById(int Id);
    
    Task<BookDto> AddBook(CreateBookDto dto);
    
    Task<bool> DeleteBook(int Id);
    
    Task<BookDto?> UpdateBook(
        int id,
        UpdateBookDto dto);
    
    Task<PagedResult<BookDto>> SearchAsync(
    SearchBookDto filter);
}