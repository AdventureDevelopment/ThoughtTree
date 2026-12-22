using System.Text;

namespace ThoughtTree.Client.App.Formatting;

internal sealed class InlineReader
{
    private const char Backslash = '\\';
    private const char Backtick = '`';
    private const char LineFeed = '\n';
    private const char OpenBracket = '[';
    private const char CloseBracket = ']';
    private const char Bang = '!';
    private const char Star = '*';
    private const char Underscore = '_';
    private const int StrikethroughLength = 2;
    private const string LinkBracket = "[";
    private const string PictureBracket = "![";

    private readonly string text;
    private readonly int offset;
    private readonly List<InlineRun> runs = [];
    private readonly List<Bracket> brackets = [];
    private readonly List<FormatSpan> spans = [];
    private readonly StringBuilder pending = new();
    private readonly EmphasisResolver emphasis;
    private readonly BracketReading bracketReading;
    private int position;

    private InlineReader(string text, int offset, BracketReading bracketReading)
    {
        this.text = text;
        this.offset = offset;
        this.bracketReading = bracketReading;
        this.emphasis = new EmphasisResolver(this.runs, this.spans, offset);
    }

    private enum BracketKind
    {
        Link,
        Picture,
    }

    private enum BracketState
    {
        Active,
        Inactive,
    }

    private enum BracketReading
    {
        Links,
        AsText,
    }

    public static IReadOnlyList<InlineText> ReadNote(string text) => ParseWithSpans(text, 0).Parts;

    public static IReadOnlyList<InlineText> ReadTitle(string text) => ParseWithSpans(text, 0, BracketReading.AsText).Parts;

    public static (IReadOnlyList<InlineText> Parts, IReadOnlyList<FormatSpan> Spans) ParseWithSpans(string text, int offset) => ParseWithSpans(text, offset, BracketReading.Links);

    private static (IReadOnlyList<InlineText> Parts, IReadOnlyList<FormatSpan> Spans) ParseWithSpans(string text, int offset, BracketReading bracketReading)
    {
        var reader = new InlineReader(text, offset, bracketReading);
        reader.ReadAll();
        return (reader.Finish(0), reader.spans);
    }

    private static bool IsPunctuation(char character) => char.IsPunctuation(character) || char.IsSymbol(character);

    private static DelimiterRole RoleOf(char delimiter, char before, char after)
    {
        var leftFlanking = !char.IsWhiteSpace(after) && (!IsPunctuation(after) || char.IsWhiteSpace(before) || IsPunctuation(before));
        var rightFlanking = !char.IsWhiteSpace(before) && (!IsPunctuation(before) || char.IsWhiteSpace(after) || IsPunctuation(after));
        var opens = delimiter == Underscore ? leftFlanking && (!rightFlanking || IsPunctuation(before)) : leftFlanking;
        var closes = delimiter == Underscore ? rightFlanking && (!leftFlanking || IsPunctuation(after)) : rightFlanking;
        return (opens, closes) switch
        {
            (true, true) => DelimiterRole.OpensAndCloses,
            (true, false) => DelimiterRole.Opens,
            (false, true) => DelimiterRole.Closes,
            (false, false) => DelimiterRole.Neither,
        };
    }

    private void ReadAll()
    {
        while (this.position < this.text.Length)
        {
            var character = this.text[this.position];
            switch (character)
            {
                case Backslash:
                    this.ReadEscape();
                    break;
                case Backtick:
                    this.ReadCode();
                    break;
                case LineFeed:
                    this.ReadLineBreak();
                    break;
                case Bang when this.ReadsBrackets() && this.At(this.position + 1) == OpenBracket:
                    this.Open(BracketKind.Picture, PictureBracket);
                    break;
                case OpenBracket when this.ReadsBrackets():
                    this.Open(BracketKind.Link, LinkBracket);
                    break;
                case CloseBracket when this.ReadsBrackets():
                    this.CloseBracketAt();
                    break;
                case Star or Underscore or EmphasisResolver.Tilde:
                    this.ReadDelimiters(character);
                    break;
                default:
                    this.pending.Append(character);
                    this.position++;
                    break;
            }
        }

        this.FlushText();
    }

    private bool ReadsBrackets() => this.bracketReading switch
    {
        BracketReading.Links => true,
        BracketReading.AsText => false,
    };

    private char At(int index) => index >= 0 && index < this.text.Length ? this.text[index] : ' ';

    private void FlushText()
    {
        if (this.pending.Length > 0)
        {
            this.runs.Add(new FinishedRun(new InlineText.Plain(this.pending.ToString())));
            this.pending.Clear();
        }
    }

    private void Add(InlineRun run)
    {
        this.FlushText();
        this.runs.Add(run);
    }

    private void ReadEscape()
    {
        var next = this.At(this.position + 1);
        if (this.position + 1 < this.text.Length && char.IsAscii(next) && IsPunctuation(next))
        {
            this.pending.Append(next);
            this.position += 2;
            return;
        }

        this.pending.Append(Backslash);
        this.position++;
    }

    private void ReadCode()
    {
        var start = this.position;
        var length = this.RunLength(start, Backtick);
        var search = start + length;
        while (search < this.text.Length)
        {
            var found = this.text.IndexOf(Backtick, search);
            if (found < 0)
            {
                break;
            }

            var closing = this.RunLength(found, Backtick);
            if (closing == length)
            {
                var content = this.text[(start + length)..found].Replace(LineFeed, ' ');
                var trimmed = content.Length > 2 && content[0] == ' ' && content[^1] == ' ' && content.Trim().Length > 0 ? content[1..^1] : content;
                this.Add(new FinishedRun(new InlineText.Code(trimmed)));
                this.spans.Add(new FormatSpan(SpanStyle.Code, this.offset + start, this.offset + found + length, length, length));
                this.position = found + length;
                return;
            }

            search = found + closing;
        }

        this.pending.Append(this.text, start, length);
        this.position = start + length;
    }

    private int RunLength(int start, char character)
    {
        var end = start;
        while (end < this.text.Length && this.text[end] == character)
        {
            end++;
        }

        return end - start;
    }

    private void ReadLineBreak()
    {
        while (this.pending.Length > 0 && this.pending[^1] == ' ')
        {
            this.pending.Length--;
        }

        this.Add(new FinishedRun(new InlineText.LineBreak()));
        this.position++;
        while (this.At(this.position) == ' ' && this.position < this.text.Length)
        {
            this.position++;
        }
    }

    private void ReadDelimiters(char delimiter)
    {
        var start = this.position;
        var count = this.RunLength(start, delimiter);
        this.position += count;
        if (delimiter == EmphasisResolver.Tilde && count != StrikethroughLength)
        {
            this.pending.Append(delimiter, count);
            return;
        }

        var role = RoleOf(delimiter, this.At(start - 1), this.At(start + count));
        this.Add(new DelimiterRun(delimiter, count, start, role));
    }

    private void Open(BracketKind kind, string opening)
    {
        this.Add(new FinishedRun(new InlineText.Plain(opening)));
        this.brackets.Add(new Bracket(this.runs.Count - 1, kind, this.position, BracketState.Active));
        this.position += opening.Length;
    }

    private void CloseBracketAt()
    {
        var closeAt = this.position;
        this.position++;
        if (this.brackets.Count == 0)
        {
            this.pending.Append(CloseBracket);
            return;
        }

        var opener = this.brackets[^1];
        this.brackets.RemoveAt(this.brackets.Count - 1);
        if (!opener.IsActive() || LinkDestination.At(this.text, this.position) is not { } destination)
        {
            this.pending.Append(CloseBracket);
            return;
        }

        this.FlushText();
        var inside = this.Finish(opener.Run + 1);
        this.runs.RemoveRange(opener.Run, this.runs.Count - opener.Run);
        var end = destination.End;
        switch (opener.Kind)
        {
            case BracketKind.Picture:
                this.runs.Add(new FinishedRun(new InlineText.Picture(inside, destination.Address)));
                break;
            case BracketKind.Link:
                this.AddLink(inside, destination.Address, opener.Start, closeAt, end);
                break;
        }

        this.position = end;
    }

    private void AddLink(List<InlineText> inside, string address, int start, int closeAt, int end)
    {
        if (LinkTarget.Parse(address) is { } target)
        {
            this.runs.Add(new FinishedRun(new InlineText.Link(inside.Count == 0 ? [new InlineText.Plain(address)] : inside, target)));
            this.spans.Add(new FormatSpan(SpanStyle.Link, this.offset + start, this.offset + end, 1, end - closeAt));
            for (var index = 0; index < this.brackets.Count; index++)
            {
                this.brackets[index] = this.brackets[index].AfterLink();
            }

            return;
        }

        this.runs.AddRange(inside.Select(part => new FinishedRun(part)));
    }

    private List<InlineText> Finish(int first)
    {
        this.FlushText();
        return this.emphasis.Finish(first);
    }

    private sealed record Bracket(int Run, BracketKind Kind, int Start, BracketState State)
    {
        public bool IsActive() => this.State switch
        {
            BracketState.Active => true,
            BracketState.Inactive => false,
        };

        public Bracket AfterLink() => this with
        {
            State = this.Kind switch
            {
                BracketKind.Picture => this.State,
                BracketKind.Link => BracketState.Inactive,
            },
        };
    }
}
