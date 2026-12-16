namespace ThoughtTree.Client.App.Formatting;

internal sealed class EmphasisResolver(List<InlineRun> runs, List<FormatSpan> spans, int offset)
{
    public const char Tilde = '~';

    private readonly List<InlineRun> runs = runs;
    private readonly List<FormatSpan> spans = spans;
    private readonly int offset = offset;

    public static List<InlineText> Merge(IEnumerable<InlineText> parts)
    {
        var merged = new List<InlineText>();
        foreach (var part in parts.Where(part => part.PlainWords is not { Length: 0 }))
        {
            if (part.PlainWords is { } words && merged.Count > 0 && merged[^1].PlainWords is { } before)
            {
                merged[^1] = new InlineText.Plain(before + words);
            }
            else
            {
                merged.Add(part);
            }
        }

        return merged;
    }

    public List<InlineText> Finish(int first)
    {
        this.Resolve(first);
        return Merge(this.runs.Skip(first).Select(run => run.AsInline()));
    }

    private static bool MakesMultipleOfThree(DelimiterRun opening, DelimiterRun closing) =>
        (opening.CanClose() || closing.CanOpen())
        && (opening.OriginalCount + closing.OriginalCount) % 3 == 0
        && !(opening.OriginalCount % 3 == 0 && closing.OriginalCount % 3 == 0);

    private void Resolve(int first)
    {
        for (var closer = first; closer < this.runs.Count; closer++)
        {
            while (this.runs[closer].Delimiters is { } closing && closing.CanClose() && this.OpenerFor(closing, first, closer) is { } opener)
            {
                closer = this.Wrap(opener, closer, closing);
            }
        }
    }

    private Opener? OpenerFor(DelimiterRun closing, int first, int closer)
    {
        for (var index = closer - 1; index >= first; index--)
        {
            if (this.runs[index].Delimiters is not { } opening || opening.Delimiter != closing.Delimiter || !opening.CanOpen())
            {
                continue;
            }

            if (closing.Delimiter == Tilde ? opening.Count == closing.Count : !MakesMultipleOfThree(opening, closing))
            {
                return new Opener(index, opening);
            }
        }

        return null;
    }

    private int Wrap(Opener opener, int closer, DelimiterRun closing)
    {
        var opening = opener.Run;
        var wrapping = Wrapping.Of(opening, closing);
        var inner = this.runs.Skip(opener.Index + 1).Take(closer - opener.Index - 1).Select(run => run.AsInline()).ToList();
        opening.UseAtEnd(wrapping.Used);
        this.spans.Add(new FormatSpan(wrapping.Style, this.offset + opening.Start + opening.Count, this.offset + closing.Start + wrapping.Used, wrapping.Used, wrapping.Used));
        closing.UseAtStart(wrapping.Used);
        this.runs.RemoveRange(opener.Index + 1, closer - opener.Index - 1);
        this.runs.Insert(opener.Index + 1, new FinishedRun(wrapping.Build(Merge(inner))));
        return opener.Index + 2;
    }

    private sealed record Opener(int Index, DelimiterRun Run);

    private sealed record Wrapping(int Used, SpanStyle Style, Func<IReadOnlyList<InlineText>, InlineText> Build)
    {
        private const int Double = 2;
        private const int Single = 1;

        public static Wrapping Of(DelimiterRun opening, DelimiterRun closing) =>
            opening.Delimiter == Tilde ? new Wrapping(Double, SpanStyle.Strikethrough, parts => new InlineText.Strikethrough(parts))
            : Math.Min(opening.Count, closing.Count) >= Double ? new Wrapping(Double, SpanStyle.Strong, parts => new InlineText.Strong(parts))
            : new Wrapping(Single, SpanStyle.Emphasis, parts => new InlineText.Emphasis(parts));
    }
}
