using ThoughtTree.Client.App.Export.Formats;

namespace ThoughtTree.Client.App.Outline;

internal sealed class TutorialReader : IDocumentVisitor<Tutorial>
{
    public Tutorial Visit(ReadDocument.Outline outline) => outline is { Lead: "", LeftOut: [], Items: [_, ..] } ? new(outline.Items) : throw NotWhole(outline);

    public Tutorial Visit(ReadDocument.Text text) => throw NotWhole(text);

    public Tutorial Visit(ReadDocument.Damaged damaged) => throw NotWhole(damaged);

    public Tutorial Visit(ReadDocument.OtherEncoding otherEncoding) => throw NotWhole(otherEncoding);

    public Tutorial Visit(ReadDocument.BeyondDevice beyondDevice) => throw NotWhole(beyondDevice);

    public Tutorial Visit(ReadDocument.NewerVersion newerVersion) => throw NotWhole(newerVersion);

    public Tutorial Visit(ReadDocument.Empty empty) => throw NotWhole(empty);

    public Tutorial Visit(ReadDocument.NeitherFormat neitherFormat) => throw NotWhole(neitherFormat);

    private static FormatException NotWhole(ReadDocument read) => new($"The tutorial is not a whole document of ThoughtTree: {read}.");
}
