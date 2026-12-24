namespace ThoughtTree.Domain.Outline;

public readonly record struct TextLength(int Characters)
{
    public static TextLength Of(string text)
    {
        var characters = 0;
        foreach (var _ in text.EnumerateRunes())
        {
            characters++;
        }

        return new(characters);
    }

    public bool Exceeds(TextLength longest) => this.Characters > longest.Characters;
}
