using FluentValidation;
using FluentValidation.Results;

namespace StockManager.Api.Extensions;

public static class ValidationExtensions
{
    public static IDictionary<string, string[]> ToDictionary(this IEnumerable<ValidationFailure> failures)
    {
        return failures
            .GroupBy(x => x.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(x => x.ErrorMessage).Distinct().ToArray());
    }
}
