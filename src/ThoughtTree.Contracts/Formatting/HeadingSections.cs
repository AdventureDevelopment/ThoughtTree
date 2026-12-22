namespace ThoughtTree.Contracts.Formatting;

public sealed record HeadingSections(string Lead, IReadOnlyList<HeadingSection> Sections)
{
    public static HeadingSections Of(IEnumerable<string> lines)
    {
        var reader = new HeadingSectionReader();
        foreach (var line in lines)
        {
            reader.Read(line);
        }

        return reader.Finished();
    }

    public override string ToString() => $"{this.Sections.Count} sections";
}
