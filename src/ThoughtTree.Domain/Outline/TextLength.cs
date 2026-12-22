namespace ThoughtTree.Domain.Outline;

public readonly record struct TextLength(int Characters)
{
    public static bool operator >(TextLength longer, TextLength shorter) => longer.Characters > shorter.Characters;

    public static bool operator <(TextLength shorter, TextLength longer) => shorter.Characters < longer.Characters;

    public static TextLength Of(string text)
    {
        var characters = 0;
        foreach (var _ in text.EnumerateRunes())
        {
            characters++;
        }

        return new(characters);
    }
}
