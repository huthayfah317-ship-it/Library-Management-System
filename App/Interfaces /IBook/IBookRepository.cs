using System;
using App.DTOs.Books;
using App.DTOs.Others;
using Domain.Entities;

namespace App.Interfaces.IBook;

public  interface  IBookRepository
{
    Task<IEnumerable<Book>> GetAllBooks(int PageNum,int PageSize);
    
    Task<Book?> GetBookById(int Id);
    
    Task AddBook(Book book);
    
    void UpdateBook(Book book);

    void DeleteBook(Book book);
    
    Task<PagedResult<Book>> SearchAsync(
    SearchBookDto filter);
}
