using FluentValidation;
using Library.Application.DTOs.Book;

namespace Library.Application.Validators;

public class CreateBookRequestValidator : AbstractValidator<CreateBookRequest>
{
    public CreateBookRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Isbn)
            .NotEmpty().WithMessage("ISBN is required.")
            .Must(isbn => isbn.Trim().Length is 10 or 13)
            .WithMessage("ISBN must be 10 or 13 characters long.");

        RuleFor(x => x.PublishedYear)
            .GreaterThan(0).WithMessage("Published year must be greater than 0.")
            .LessThanOrEqualTo(DateTime.UtcNow.Year)
            .WithMessage("Published year cannot be in the future.");

        RuleFor(x => x.AuthorId)
            .GreaterThan(0).WithMessage("AuthorId must be a valid positive number.");
    }
}