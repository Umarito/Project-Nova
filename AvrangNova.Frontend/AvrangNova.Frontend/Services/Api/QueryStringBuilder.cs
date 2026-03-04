using System.Globalization;
using Microsoft.AspNetCore.WebUtilities;

namespace AvrangNova.Frontend.Services.Api;

public static class QueryStringBuilder
{
    public static string Build(string path, params object?[] sources)
    {
        var values = new Dictionary<string, string?>();

        foreach (var source in sources)
        {
            if (source is null)
            {
                continue;
            }

            var properties = source.GetType().GetProperties();

            foreach (var property in properties)
            {
                var value = property.GetValue(source);

                if (value is null)
                {
                    continue;
                }

                string serialized = value switch
                {
                    bool boolValue => boolValue.ToString().ToLowerInvariant(),
                    Enum enumValue => Convert.ToInt32(enumValue, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),
                    IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                    _ => value.ToString() ?? string.Empty
                };

                values[property.Name] = serialized;
            }
        }

        return QueryHelpers.AddQueryString(path, values!);
    }
}
