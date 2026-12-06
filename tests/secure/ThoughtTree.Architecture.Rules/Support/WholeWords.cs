using System.Text.RegularExpressions;

namespace ThoughtTree.Architecture.Rules.Support;

internal static class WholeWords
{
    public static Regex Matching(IEnumerable<string> words, RegexOptions options = RegexOptions.None) =>
        new($@"\b({string.Join('|', words.Select(Regex.Escape))})\b", RegexOptions.CultureInvariant | options);
}
