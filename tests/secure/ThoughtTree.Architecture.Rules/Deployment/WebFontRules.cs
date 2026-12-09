using System.Text.Json;
using System.Text.RegularExpressions;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Deployment;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-096")]
public sealed partial class WebFontRules
{
    private const string FontList = "eng/fonts/web-fonts.json";

    [Fact]
    public void Every_font_a_page_or_stylesheet_names_is_built_from_the_font_list()
    {
        var built = BuiltFonts();

        NamedFonts().Where(named => !built.Contains(named.Font)).Select(named => $"{named.File}: {named.Font}")
            .ShouldBeEmpty($"every font file under wwwroot comes from {FontList}");
    }

    [Fact]
    public void The_pages_and_stylesheets_name_at_least_one_font()
    {
        NamedFonts().ShouldNotBeEmpty();
    }

    private static HashSet<string> BuiltFonts()
    {
        using var list = JsonDocument.Parse(File.ReadAllText(Repository.PathOf(FontList)));
        return list.RootElement.GetProperty("faces").EnumerateArray()
            .Select(face => face.GetProperty("output").GetString() ?? "")
            .ToHashSet(StringComparer.Ordinal);
    }

    private static List<NamedFont> NamedFonts() =>
        Repository.Files("src", "*.*")
            .Where(file => Repository.Relative(file).Contains("/wwwroot/", StringComparison.Ordinal) && (file.EndsWith(".css", StringComparison.Ordinal) || file.EndsWith(".html", StringComparison.Ordinal)))
            .SelectMany(file => FontReference().Matches(File.ReadAllText(file))
                .Select(match => new NamedFont(Repository.Relative(file), Repository.Relative(Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, match.Groups["font"].Value))))))
            .ToList();

    [GeneratedRegex(@"(?:url\(|href=)[""'](?<font>[^""']+\.woff2)[""']", RegexOptions.CultureInvariant)]
    private static partial Regex FontReference();

    private sealed record NamedFont(string File, string Font);
}
