using System.Text.RegularExpressions;

namespace ThoughtTree.Architecture.Rules.Support;

/// <summary>Builds a pattern that finds any of the listed words or phrases as whole words only.</summary>
internal static class WholeWords
{
    public static Regex Matching(IEnumerable<string> words, RegexOptions options = RegexOptions.None) =>
        new($@"\b({string.Join('|', words.Select(Regex.Escape))})\b", RegexOptions.CultureInvariant | options);
}
