namespace EBCaseStudy.Helpers;

public static class CategoryHelper
{
    private static readonly Dictionary<string, string> CategoryColors = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Lumber"] = "#8B6914",
        ["Plumbing"] = "#2563EB",
        ["Electrical"] = "#F59E0B",
        ["Tools"] = "#64748B",
        ["Paint"] = "#EC4899",
        ["Hardware"] = "#475569",
        ["Garden"] = "#16A34A",
        ["Concrete"] = "#78716C",
        ["Insulation"] = "#06B6D4",
        ["Other"] = "#6366F1"
    };

    public static string GetColor(string category)
        => CategoryColors.TryGetValue(category, out var color) ? color : "#6366F1";

    public static string GetInitials(string name)
    {
        var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length >= 2)
            return $"{words[0][0]}{words[1][0]}".ToUpperInvariant();
        return name.Length >= 2 ? name[..2].ToUpperInvariant() : name.ToUpperInvariant();
    }
}
