using System.Text;

namespace ThoughtTree.Client.App.Formatting;

internal sealed class InlineReader
{
    private const char Backslash = '\\';
    private const char Backtick = '`';
    private const char LineBreak = '\n';
    private const char OpenBracket = '[';
    private const char CloseBracket = ']';
    private const char Bang = '!';
    private const char Star = '*';
    private const char Underscore = '_';
    private const char Tilde = '~';

    private readonly string text;
    private readonly int offset;
    private readonly List<InlineRun> runs = [];
    private readonly List<(int Run, bool IsPicture, int Start, bool Active)> brackets = [];
    private readonly List<FormatSpan> spans = [];
    private readonly StringBuilder pending = new();
    private int position;

    private InlineReader(string text, int offset)
    {
        this.text = text;
        this.offset = offset;
    }

    public static IReadOnlyList<InlineText> Read(string text) => Parse(text, 0).Parts;

    public static (IReadOnlyList<InlineText> Parts, IReadOnlyList<FormatSpan> Spans) Parse(string text, int offset)
    {
        var reader = new InlineReader(text, offset);
        reader.ReadAll();
        return (reader.Finish(0), reader.spans);
    }

    private static bool IsPunctuation(char character) => char.IsPunctuation(character) || char.IsSymbol(character);

    private static List<InlineText> Merge(IEnumerable<InlineText> parts)
    {
        var merged = new List<InlineText>();
        foreach (var part in parts.Where(part => !part.IsText() || part.Text.Length > 0))
        {
            if (part.IsText() && merged.Count > 0 && merged[^1].IsText())
            {
                merged[^1] = InlineText.Plain(merged[^1].Text + part.Text);
            }
            else
            {
                merged.Add(part);
            }
        }

        return merged;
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
                case LineBreak:
                    this.ReadLineBreak();
                    break;
                case Bang when this.At(this.position + 1) == OpenBracket:
                    this.OpenBracketAt(isPicture: true);
                    break;
                case OpenBracket:
                    this.OpenBracketAt(isPicture: false);
                    break;
                case CloseBracket:
                    this.CloseBracketAt();
                    break;
                case Star or Underscore or Tilde:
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

    private char At(int index) => index >= 0 && index < this.text.Length ? this.text[index] : ' ';

    private void FlushText()
    {
        if (this.pending.Length > 0)
        {
            this.runs.Add(InlineRun.Literal(this.pending.ToString()));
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
                var content = this.text[(start + length)..found].Replace(LineBreak, ' ');
                var trimmed = content.Length > 2 && content[0] == ' ' && content[^1] == ' ' && content.Trim().Length > 0 ? content[1..^1] : content;
                this.Add(InlineRun.Finished(InlineText.Code(trimmed)));
                this.spans.Add(new FormatSpan(InlineElement.Code, this.offset + start, this.offset + found + length, length, length));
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

        this.Add(InlineRun.Finished(InlineText.LineBreak));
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
        if (delimiter == Tilde && count != 2)
        {
            this.pending.Append(delimiter, count);
            return;
        }

        var before = start == 0 ? ' ' : this.text[start - 1];
        var after = this.At(start + count);
        var leftFlanking = !char.IsWhiteSpace(after) && (!IsPunctuation(after) || char.IsWhiteSpace(before) || IsPunctuation(before));
        var rightFlanking = !char.IsWhiteSpace(before) && (!IsPunctuation(before) || char.IsWhiteSpace(after) || IsPunctuation(after));
        var canOpen = delimiter == Underscore ? leftFlanking && (!rightFlanking || IsPunctuation(before)) : leftFlanking;
        var canClose = delimiter == Underscore ? rightFlanking && (!leftFlanking || IsPunctuation(after)) : rightFlanking;
        this.Add(InlineRun.DelimiterRun(delimiter, count, start, canOpen, canClose));
    }

    private void OpenBracketAt(bool isPicture)
    {
        var length = isPicture ? 2 : 1;
        this.Add(InlineRun.Literal(this.text.Substring(this.position, length)));
        this.brackets.Add((this.runs.Count - 1, isPicture, this.position, true));
        this.position += length;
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
        if (!opener.Active || this.Destination(this.position) is not { } destination)
        {
            this.pending.Append(CloseBracket);
            return;
        }

        this.FlushText();
        var inside = this.Finish(opener.Run + 1);
        this.runs.RemoveRange(opener.Run, this.runs.Count - opener.Run);
        var end = destination.End;
        if (opener.IsPicture)
        {
            this.runs.Add(InlineRun.Finished(InlineText.Picture(inside, destination.Address)));
        }
        else
        {
            this.AddLink(inside, destination.Address, opener.Start, closeAt, end);
        }

        this.position = end;
    }

    private void AddLink(List<InlineText> inside, string address, int start, int closeAt, int end)
    {
        if (LinkTarget.Parse(address) is { } target)
        {
            this.runs.Add(InlineRun.Finished(InlineText.Link(inside.Count == 0 ? [InlineText.Plain(address)] : inside, target)));
            this.spans.Add(new FormatSpan(InlineElement.Link, this.offset + start, this.offset + end, 1, end - closeAt));
            for (var index = 0; index < this.brackets.Count; index++)
            {
                this.brackets[index] = this.brackets[index] with { Active = this.brackets[index].IsPicture };
            }

            return;
        }

        this.runs.AddRange(inside.Select(InlineRun.Finished));
    }

    private (string Address, int End)? Destination(int start)
    {
        if (this.At(start) != '(' || start >= this.text.Length)
        {
            return null;
        }

        var close = this.text.IndexOf(')', start + 1);
        if (close < 0)
        {
            return null;
        }

        var inside = this.text[(start + 1)..close];
        var depth = 0;
        var end = start + 1;
        for (; end < this.text.Length; end++)
        {
            var character = this.text[end];
            if (character == '(')
            {
                depth++;
            }
            else if (character == ')')
            {
                if (depth == 0)
                {
                    break;
                }

                depth--;
            }
            else if (char.IsWhiteSpace(character))
            {
                return null;
            }
        }

        if (end >= this.text.Length || inside.Length == 0)
        {
            return null;
        }

        return (this.text[(start + 1)..end], end + 1);
    }

    private List<InlineText> Finish(int first)
    {
        this.FlushText();
        this.ProcessEmphasis(first);
        return Merge(this.runs.Skip(first).Select(run => run.AsInline()));
    }

    private void ProcessEmphasis(int first)
    {
        for (var closer = first; closer < this.runs.Count; closer++)
        {
            while (this.runs[closer] is { CanClose: true } closing && closing.IsDelimiter() && this.OpenerFor(closing, first, closer) is { } opener)
            {
                closer = this.Wrap(opener, closer);
            }
        }
    }

    private int? OpenerFor(InlineRun closing, int first, int closer)
    {
        for (var index = closer - 1; index >= first; index--)
        {
            var opening = this.runs[index];
            if (!opening.IsDelimiter() || opening.Delimiter != closing.Delimiter || !opening.CanOpen)
            {
                continue;
            }

            var multipleOfThree = (opening.CanClose || closing.CanOpen) && (opening.OriginalCount + closing.OriginalCount) % 3 == 0
                && !(opening.OriginalCount % 3 == 0 && closing.OriginalCount % 3 == 0);
            if (closing.Delimiter == Tilde ? opening.Count == closing.Count : !multipleOfThree)
            {
                return index;
            }
        }

        return null;
    }

    private int Wrap(int opener, int closer)
    {
        var opening = this.runs[opener];
        var closing = this.runs[closer];
        var used = opening.Delimiter == Tilde ? 2 : Math.Min(2, Math.Min(opening.Count, closing.Count));
        var style = opening.Delimiter == Tilde ? InlineElement.Strikethrough : used == 2 ? InlineElement.Strong : InlineElement.Emphasis;
        Func<IReadOnlyList<InlineText>, InlineText> styled = opening.Delimiter == Tilde ? InlineText.Strikethrough : used == 2 ? InlineText.Strong : InlineText.Emphasis;
        var inner = this.runs.Skip(opener + 1).Take(closer - opener - 1).Select(run => run.AsInline()).ToList();
        opening.Count -= used;
        this.spans.Add(new FormatSpan(style, this.offset + opening.Start + opening.Count, this.offset + closing.Start + used, used, used));
        closing.Count -= used;
        closing.Start += used;
        this.runs.RemoveRange(opener + 1, closer - opener - 1);
        this.runs.Insert(opener + 1, InlineRun.Finished(styled(Merge(inner))));
        return opener + 2;
    }
}
