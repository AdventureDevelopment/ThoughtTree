using System.Globalization;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.Trial.App.Core;

internal static class TitleLimit
{
    public static DraftText Cut(DraftText before, DraftText typed)
    {
        if (Fits(typed.Text))
        {
            return typed;
        }

        var untouchedEnd = EqualCharactersAtTheEnd(before.Text, typed.Text);
        var end = typed.Text[^untouchedEnd..];
        var cut = LongestStart(typed.Text[..^untouchedEnd], end) + end;
        return new DraftText(Fits(cut) ? cut : LongestStart(cut, ""));
    }

    private static bool Fits(string text) => !TextLength.Of(new Title(text).Text).Exceeds(Title.Longest);

    private static int EqualCharactersAtTheEnd(string before, string typed)
    {
        var equal = 0;
        while (equal < before.Length && equal < typed.Length && before[^(equal + 1)] == typed[^(equal + 1)])
        {
            equal++;
        }

        return equal > 0 && char.IsLowSurrogate(typed[^equal]) ? equal - 1 : equal;
    }

    private static string LongestStart(string text, string end)
    {
        var starts = StringInfo.ParseCombiningCharacters(text);
        var fitting = 0;
        var tooLong = starts.Length + 1;
        while (tooLong - fitting > 1)
        {
            var middle = (fitting + tooLong) / 2;
            (fitting, tooLong) = Fits(StartOf(text, starts, middle) + end) ? (middle, tooLong) : (fitting, middle);
        }

        return StartOf(text, starts, fitting);
    }

    private static string StartOf(string text, int[] starts, int count) => count < starts.Length ? text[..starts[count]] : text;
}
