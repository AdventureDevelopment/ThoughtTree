namespace ThoughtTree.Client.App.Focus;

internal sealed record TextChange(string Before, string Inserted, string After)
{
    public static TextChange Between(string before, string after)
    {
        var start = CommonStart(before, after);
        var end = CommonEnd(before, after, start);
        var insertedLength = after.Length - start - end;
        var removesNothing = before.Length == start + end;
        if (removesNothing)
        {
            start = InsertedAsEarlyAsPossible(after, start, insertedLength);
        }

        return new(after[..start], after.Substring(start, insertedLength), after[(start + insertedLength)..]);
    }

    private static int CommonStart(string before, string after)
    {
        var shorter = Math.Min(before.Length, after.Length);
        var start = 0;
        while (start < shorter && before[start] == after[start])
        {
            start++;
        }

        return start;
    }

    private static int CommonEnd(string before, string after, int commonStart)
    {
        var shorterRest = Math.Min(before.Length, after.Length) - commonStart;
        var end = 0;
        while (end < shorterRest && before[before.Length - 1 - end] == after[after.Length - 1 - end])
        {
            end++;
        }

        return end;
    }

    private static int InsertedAsEarlyAsPossible(string after, int start, int insertedLength)
    {
        var earliest = start;
        while (insertedLength > 0 && earliest > 0 && after[earliest - 1] == after[earliest - 1 + insertedLength])
        {
            earliest--;
        }

        return earliest;
    }
}
