using System.Text;

namespace ThoughtTree.Client.App.Import;

internal static class SampleWords
{
    private const int MostWords = 4;

    private const int LongestInBytes = 40;

    private const byte LastSpace = 0x20;

    private const byte FirstOtherLetter = 0x80;

    private const string Separator = " | ";

    private const string ShownSeparator = " · ";

    public static string AsShown(string decoded) => decoded.Replace(Separator, ShownSeparator, StringComparison.Ordinal);

    public static byte[] In(ReadOnlySpan<byte> content)
    {
        var words = new List<byte[]>();
        var start = 0;
        while (words.Count < MostWords && start < content.Length)
        {
            var length = content[start..].IndexOfAnyInRange((byte)0, LastSpace) is >= 0 and var end ? end : content.Length - start;
            var word = content.Slice(start, Math.Min(length, LongestInBytes));
            if (word.IndexOfAnyInRange(FirstOtherLetter, byte.MaxValue) >= 0 && !Holds(words, word))
            {
                words.Add(word.ToArray());
            }

            start += length + 1;
        }

        var separator = Encoding.UTF8.GetBytes(Separator);
        return words.SelectMany((word, index) => index == 0 ? word : [.. separator, .. word]).ToArray();
    }

    private static bool Holds(List<byte[]> words, ReadOnlySpan<byte> word)
    {
        foreach (var known in words)
        {
            if (word.SequenceEqual(known))
            {
                return true;
            }
        }

        return false;
    }
}
