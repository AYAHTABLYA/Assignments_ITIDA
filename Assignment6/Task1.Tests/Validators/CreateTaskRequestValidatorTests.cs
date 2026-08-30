using Task1.DTOs;
using Task1.Validators;
using Xunit;

namespace Task1.Tests.Validators
{
    public class CreateTaskRequestValidatorTests
    {
        private readonly CreateTaskRequestValidator _validator = new();

        [Fact]
        public void Validate_EmptyTitle_ReturnsExpectedErrorMessage()
        {
            var request = new CreateTaskRequestDTO
            {
                Title = string.Empty,
                Status = "Pending",
                DueDate = DateTime.UtcNow.AddDays(1)
            };

            var result = _validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e =>
                e.PropertyName == nameof(CreateTaskRequestDTO.Title) &&
                e.ErrorMessage == "Title is required.");
        }

        [Fact]
        public void Validate_TitleExceeding200Characters_ReturnsMaxLengthErrorMessage()
        {
            var request = new CreateTaskRequestDTO
            {
                Title = new string('a', 201),
                Status = "Pending",
                DueDate = DateTime.UtcNow.AddDays(1)
            };

            var result = _validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e =>
                e.PropertyName == nameof(CreateTaskRequestDTO.Title) &&
                e.ErrorMessage == "Title must not exceed 200 characters.");
        }

        [Fact]
        public void Validate_TitleContainingScriptTag_ReturnsNoHtmlTagsErrorMessage()
        {
            var request = new CreateTaskRequestDTO
            {
                Title = "<script>alert('xss')</script>",
                Status = "Pending",
                DueDate = DateTime.UtcNow.AddDays(1)
            };

            var result = _validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e =>
                e.PropertyName == nameof(CreateTaskRequestDTO.Title) &&
                e.ErrorMessage == "Title must not contain HTML tags.");
        }

        [Fact]
        public void Validate_PastDueDate_ReturnsFutureDateErrorMessage()
        {
            var request = new CreateTaskRequestDTO
            {
                Title = "Valid title",
                Status = "Pending",
                DueDate = DateTime.UtcNow.AddDays(-1)
            };

            var result = _validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e =>
                e.PropertyName == nameof(CreateTaskRequestDTO.DueDate) &&
                e.ErrorMessage == "Due date must be in the future.");
        }

        [Fact]
        public void Validate_ValidRequest_ReturnsNoValidationErrors()
        {
            var request = new CreateTaskRequestDTO
            {
                Title = "Finish the FluentValidation assignment",
                Status = "Pending",
                DueDate = DateTime.UtcNow.AddDays(3)
            };

            var result = _validator.Validate(request);

            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public void Validate_ValidRequestWithoutDueDate_ReturnsNoValidationErrors()
        {
            var request = new CreateTaskRequestDTO
            {
                Title = "Finish the FluentValidation assignment",
                Status = "Pending",
                DueDate = null
            };

            var result = _validator.Validate(request);

            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }
    }
}