using System;
using App.DTOs.Books;
using FluentValidation;


namespace App.Common.Validation;

public sealed class BookDtoValidator : AbstractValidator<BookDto>
{
   /* public BookDtoValidator()
    {
        RuleFor(x=>x.Name).NotEmpty().WithMessage("The name shouldn't be empty");
        
        RuleFor(x=>x.Type).IsInEnum().WithMessage("wrong type");
        
       // RuleFor(x=>x.authorDto).SetValidator(new AuthorDtoValidator()!);
    }*/
}