using System.ComponentModel.DataAnnotations;

namespace PruebaCodex.AuthApi.Services;

public static class ValidationHelper
{
    public static bool TryValidate<T>(T model, out Dictionary<string, string[]> errors)
    {
        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(model!);
        var isValid = Validator.TryValidateObject(model!, context, validationResults, validateAllProperties: true);

        errors = validationResults
            .SelectMany(result => result.MemberNames.DefaultIfEmpty(string.Empty)
                .Select(member => new { member, result.ErrorMessage }))
            .GroupBy(x => string.IsNullOrWhiteSpace(x.member) ? "general" : x.member)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.ErrorMessage ?? "Error de validación").ToArray()
            );

        return isValid;
    }
}
