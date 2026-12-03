internal static partial class ErrorMessageRenderer
{
    [GeneratedRegex(@"\{(?<name>[A-Za-z_][A-Za-z0-9_]*)\}|[{}]")]
    private static partial Regex PlaceholderPattern();

    public static string Render(
        string messageTemplate,
        object? parameters)
    {
        return PlaceholderPattern().Replace(messageTemplate, match =>
        {
            var nameGroup = match.Groups["name"];

            if (!nameGroup.Success)
            {
                throw new InvalidOperationException(
                    $"Invalid error message template '{messageTemplate}'.");
            }

            var name = nameGroup.Value;

            var property = parameters?.GetType().GetProperty(
                name,
                BindingFlags.Public | BindingFlags.Instance);

            if (property is null)
            {
                throw new InvalidOperationException(
                    $"Unable to resolve error message placeholder '{name}'.");
            }

            var value = property.GetValue(parameters);

            return Convert.ToString(value, CultureInfo.InvariantCulture)
                ?? string.Empty;
        });
    }
}
