using System;
using App.DTOs.Authors; 
using App.Interfaces.Others; 
using App.Interfaces.IAuthor; 
using Domain.Entities;
using MapsterMapper;
using Mapster;
using App.Exceptions;

namespace App.Services;
public class AuthorService: IAuthorService
{
    private readonly IMapper _mapper;

    private readonly IUnitOfWork _unitOfWork;

    public AuthorService(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthorDto> AddAuthor(CreateAuthorDto dto)
    {
        Author author = _mapper.Map<Author>(dto);

        await _unitOfWork.Authors.AddAuthor(author);
        
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<AuthorDto>(author);
    }

    public async Task<bool> DeleteAuthor(int id)
    {
        var author = await _unitOfWork.Authors.GetAuthorById(id);

        if (author == null)
            return false;
            
        if (author.Books.Any())
        {
            throw new ConflictException(
            "Cannot delete an author who has books.");
        }
     
        _unitOfWork.Authors.DeleteAuthor(author);
        
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<AuthorDto>> GetAllAuthor(int PageNum, int PageSize)
    {
        IEnumerable<AuthorDto> authors = await _unitOfWork.Authors.GetAllAuthors(PageNum, PageSize);
        return authors;
    }

    public async Task<AuthorDto?> GetAuthorById(int Id)
    {
        Author? author = await _unitOfWork.Authors.GetAuthorById(Id);

        if (author != null)
        {
            AuthorDto authorDto = _mapper.Map<AuthorDto>(author);
            return authorDto;
        }
        else
        {
            return null;

        }

    }

    public async Task<AuthorDto?> UpdateAuthor(
        int id,
        UpdateAuthorDto dto)
    {
        var author = await _unitOfWork.Authors.GetAuthorById(id);

        if (author == null)
            return null;

        dto.Adapt(author);

        _unitOfWork.Authors.UpdateAuthor(author);
        
        await _unitOfWork.SaveChangesAsync();

        return author.Adapt<AuthorDto>();
    }

}