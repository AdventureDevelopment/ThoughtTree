namespace ThoughtTree.Client.App.Formatting;

internal sealed record LinkDestination(string Address, int End)
{
    private const char Opening = '(';
    private const char Closing = ')';

    public static LinkDestination? At(string text, int start)
    {
        if (start >= text.Length || text[start] != Opening)
        {
            return null;
        }

        var depth = 0;
        for (var index = start + 1; index < text.Length; index++)
        {
            var character = text[index];
            if (char.IsWhiteSpace(character))
            {
                return null;
            }

            if (character == Opening)
            {
                depth++;
            }
            else if (character == Closing && depth > 0)
            {
                depth--;
            }
            else if (character == Closing)
            {
                return Between(text, start, index);
            }
        }

        return null;
    }

    private static LinkDestination? Between(string text, int opening, int closing)
    {
        var address = text[(opening + 1)..closing];
        return address.Length == 0 ? null : new LinkDestination(address, closing + 1);
    }
}
