using System; 
using FluentValidation;
using App.DTOs.Books;
namespace App.Common.Validation; 
public class SearchBookValidator : AbstractValidator<SearchBookDto>
{
    public SearchBookValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinPrice.HasValue);

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxPrice.HasValue);

        RuleFor(x => x)
            .Must(x =>
                !x.MinPrice.HasValue ||
                !x.MaxPrice.HasValue ||
                x.MinPrice <= x.MaxPrice)
            .WithMessage("MinPrice cannot exceed MaxPrice.");

        RuleFor(x => x.SortBy)
            .Must(x => new[]
            {
                "Id",
                "Title",
                "Price",
                "PublicationYear"
            }.Contains(x, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Invalid sorting field.");
    }
}