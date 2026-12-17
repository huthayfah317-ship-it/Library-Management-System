using System;
using App.DTOs.Books; 
using  App.DTOs.Authors; 
using Domain.Entities;
using MapsterMapper;
using Mapster;
using App.Interfaces.IBook; 
using App.DTOs.Others; 
using App.Interfaces.Others; 
using App.Exceptions; 
namespace App.Services;

public class BookService : IBookService
{
    private readonly IMapper _mapper;
    
    private readonly IUnitOfWork _unitOfWork;
    
    public BookService(IMapper mapper,IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BookDto> AddBook(CreateBookDto dto)
    {
        var author = await _unitOfWork.Authors.GetAuthorById(dto.AuthorId);

        if (author == null){
            throw new NotFoundException("Author not found.");}
            
        Book book =_mapper.Map<Book>(dto);

        await _unitOfWork.Books.AddBook(book);

        var createdBook = await _unitOfWork.Books.GetBookById(book.Id);
        
        await _unitOfWork.SaveChangesAsync();

        return createdBook!.Adapt<BookDto>();
    }

    public async Task<bool> DeleteBook(int id)
    {
        var book = await _unitOfWork.Books.GetBookById(id);

        if (book == null)
            return false;

        _unitOfWork.Books.DeleteBook(book);
        
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooks(int PageNum, int PageSize)
    {
        IEnumerable<Book> books = await _unitOfWork.Books.GetAllBooks(PageNum, PageSize);
        return _mapper.Map<IEnumerable<BookDto>>(books);
    }

    public async Task<BookDto?> GetBookById(int Id)
    {
        Book? book = await _unitOfWork.Books.GetBookById(Id);
        return _mapper.Map<BookDto?>(book);
    }

    public async Task<BookDto?> UpdateBook(
        int id,
        UpdateBookDto dto)
    {
        var book = await _unitOfWork.Books.GetBookById(id);

        if (book == null)
            return null;

        var author = await _unitOfWork.Authors.GetAuthorById(dto.AuthorId);

        if (author == null)
            throw new NotFoundException("Author not found.");

        dto.Adapt(book);

        _unitOfWork.Books.UpdateBook(book);
        
        await _unitOfWork.SaveChangesAsync();

        return book.Adapt<BookDto>();
    }

    
    
   public async Task<PagedResult<BookDto>> SearchAsync(
    SearchBookDto filter)
   {
    var result = await _unitOfWork.Books.SearchAsync(filter);

    return new PagedResult<BookDto>
    {
        Items = result.Items.Adapt<IEnumerable<BookDto>>(),
        PageNumber = result.PageNumber,
        PageSize = result.PageSize,
        TotalCount = result.TotalCount
    };
   }
}