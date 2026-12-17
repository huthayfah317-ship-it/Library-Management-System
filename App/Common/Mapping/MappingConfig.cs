using System;
using Mapster;
using MapsterMapper;
using App.DTOs.Books;
using Domain.Entities; 
namespace App.Common.Mapping;


public static class MappingConfig
{
    public static void Register()
    {
        TypeAdapterConfig.GlobalSettings
            .NewConfig<Book, BookDto>()
            .Map(dest => dest.AuthorName,
                 src => src.Author.Name);
    }
}