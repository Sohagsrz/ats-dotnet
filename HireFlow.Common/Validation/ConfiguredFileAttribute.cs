using HireFlow.Common.Configuration;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.Validation
{
    public class ConfiguredFileAttribute : ValidationAttribute
    {
        private readonly string categoryKey;

        public ConfiguredFileAttribute(string categoryKey)
        {
            this.categoryKey = categoryKey;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            if (value is not IFormFile file)
                return new ValidationResult("Invalid file upload.");

            var settings = (FileStorageSettings?)validationContext.GetService(typeof(FileStorageSettings));
            if (settings == null || !settings.Categories.TryGetValue(this.categoryKey, out var rule))
                return new ValidationResult($"File storage configuration for '{this.categoryKey}' is missing.");

            if (file.Length <= 0 || file.Length > rule.MaxSizeInBytes)
                return new ValidationResult($"File size must not exceed {rule.MaxSizeInMb} MB.");

            if (!rule.IsExtensionAllowed(file.FileName))
                return new ValidationResult($"Allowed file types: {string.Join(", ", rule.AllowedExtensions)}");

            return ValidationResult.Success;
        }
    }
}
