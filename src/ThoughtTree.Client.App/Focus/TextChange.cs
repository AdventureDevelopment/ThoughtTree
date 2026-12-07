namespace ThoughtTree.Client.App.Focus;

internal sealed record TextChange(string Before, string Inserted, string After)
{
    public static TextChange Between(string old, string changed)
    {
        var shorter = Math.Min(old.Length, changed.Length);
        var start = 0;
        while (start < shorter && old[start] == changed[start])
        {
            start++;
        }

        var end = 0;
        while (end < shorter - start && old[old.Length - 1 - end] == changed[changed.Length - 1 - end])
        {
            end++;
        }

        var insertedLength = changed.Length - start - end;
        var removesNothing = old.Length == start + end;
        while (removesNothing && insertedLength > 0 && start > 0 && changed[start - 1] == changed[start - 1 + insertedLength])
        {
            start--;
        }

        return new(changed[..start], changed.Substring(start, insertedLength), changed[(start + insertedLength)..]);
    }
}
