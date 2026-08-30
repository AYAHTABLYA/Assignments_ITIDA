using FluentValidation;
using Task1.DTOs;

namespace Task1.Validators
{
    public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequestDTO>
    {
        public CreateTaskRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(200).WithMessage("Title must not exceed 200 characters.")
                .Must(title => !ContainsHtmlTags(title))
                    .WithMessage("Title must not contain HTML tags.");

            RuleFor(x => x.DueDate)
                .Must(dueDate => !dueDate.HasValue || dueDate.Value > DateTime.UtcNow)
                .WithMessage("Due date must be in the future.");
        }

        private static bool ContainsHtmlTags(string? value) =>
            !string.IsNullOrEmpty(value) && System.Text.RegularExpressions.Regex.IsMatch(value, "<[^>]+>");
    }
}