namespace ThoughtTree.Testing.Outline;

public static class OpmlText
{
    private const string LineBreakInAnAttribute = "&#10;";

    public static string Of(string outlines) => $"<opml><body>{outlines}</body></opml>";

    public static string Outline(string title, string note = "", string attributes = "", string inside = "") => $"{Start(title, note, attributes)}{inside}</outline>";

    public static string Wide(string top, int inside, string attributesOfTheTop = "") =>
        Of(Outline(top, attributes: attributesOfTheTop, inside: string.Concat(Enumerable.Range(1, inside).Select(number => Outline($"Item {number}")))));

    public static string Chain(string title, int steps, IReadOnlyDictionary<int, string>? notes = null) =>
        Of(string.Concat(Enumerable.Range(1, steps).Select(number => Start($"{title} {number}", notes?.GetValueOrDefault(number) ?? "", "")))
            + string.Concat(Enumerable.Repeat("</outline>", steps)));

    private static string Start(string title, string note, string attributes)
    {
        var noteAttribute = note.Length > 0 ? $" _note=\"{note.Replace("\n", LineBreakInAnAttribute, StringComparison.Ordinal)}\"" : "";
        return $"<outline text=\"{title}\"{noteAttribute}{attributes}>";
    }
}
