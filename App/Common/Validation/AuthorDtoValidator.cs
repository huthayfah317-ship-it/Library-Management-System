
using App.DTOs.Authors;
using FluentValidation;

namespace App.Common.Validation;

public sealed class AuthorDtoValidator : AbstractValidator<AuthorDto>
{
   /* public AuthorDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("The name is required");

        RuleFor(x => x.bookDtos)
            .NotNull()
            .NotEmpty()
            .WithMessage("The books are required");

        RuleForEach(x => x.bookDtos)
            .SetValidator(new BookDtoValidator());
    }*/
}
