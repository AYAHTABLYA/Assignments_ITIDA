using Task1.DTOs;
using Task1.Validators;
using Xunit;

namespace Task1.Tests.Validators
{
    public class UpdateTaskRequestValidatorTests
    {
        private readonly UpdateTaskRequestValidator _validator = new();

        [Fact]
        public void Validate_EmptyTitle_ReturnsExpectedErrorMessage()
        {
            var request = new UpdateTaskRequestDTO
            {
                Title = string.Empty,
                IsCompleted = false,
                Status = "Pending",
                DueDate = DateTime.UtcNow.AddDays(1)
            };

            var result = _validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e =>
                e.PropertyName == nameof(UpdateTaskRequestDTO.Title) &&
                e.ErrorMessage == "Title is required.");
        }

        [Fact]
        public void Validate_TitleExceeding200Characters_ReturnsMaxLengthErrorMessage()
        {
            var request = new UpdateTaskRequestDTO
            {
                Title = new string('a', 201),
                IsCompleted = false,
                Status = "Pending",
                DueDate = DateTime.UtcNow.AddDays(1)
            };

            var result = _validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e =>
                e.PropertyName == nameof(UpdateTaskRequestDTO.Title) &&
                e.ErrorMessage == "Title must not exceed 200 characters.");
        }

        [Fact]
        public void Validate_TitleContainingScriptTag_ReturnsNoHtmlTagsErrorMessage()
        {
            var request = new UpdateTaskRequestDTO
            {
                Title = "<script>alert('xss')</script>",
                IsCompleted = false,
                Status = "Pending",
                DueDate = DateTime.UtcNow.AddDays(1)
            };

            var result = _validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e =>
                e.PropertyName == nameof(UpdateTaskRequestDTO.Title) &&
                e.ErrorMessage == "Title must not contain HTML tags.");
        }

        [Fact]
        public void Validate_PastDueDate_ReturnsFutureDateErrorMessage()
        {
            var request = new UpdateTaskRequestDTO
            {
                Title = "Valid title",
                IsCompleted = false,
                Status = "Pending",
                DueDate = DateTime.UtcNow.AddDays(-1)
            };

            var result = _validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e =>
                e.PropertyName == nameof(UpdateTaskRequestDTO.DueDate) &&
                e.ErrorMessage == "Due date must be in the future.");
        }

        [Fact]
        public void Validate_ValidRequest_ReturnsNoValidationErrors()
        {
            var request = new UpdateTaskRequestDTO
            {
                Title = "Finish the FluentValidation assignment",
                IsCompleted = true,
                Status = "Completed",
                DueDate = DateTime.UtcNow.AddDays(3)
            };

            var result = _validator.Validate(request);

            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public void Validate_ValidRequestWithoutDueDate_ReturnsNoValidationErrors()
        {
            var request = new UpdateTaskRequestDTO
            {
                Title = "Finish the FluentValidation assignment",
                IsCompleted = false,
                Status = "Pending",
                DueDate = null
            };

            var result = _validator.Validate(request);

            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }
    }
}