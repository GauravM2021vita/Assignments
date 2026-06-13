using UnitConversion.Domain.Enums;

namespace UnitConversion.Application.Common;

public static class CategoryParser
{
    public static bool TryParse(string? value, out UnitCategory category)
    {
        category = default;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return Enum.TryParse(value.Trim(), ignoreCase: true, out category) &&
               Enum.IsDefined(category);
    }
}

