using ThoughtTree.Client.App.Export.Formats;

namespace ThoughtTree.Client.App.Import;

internal sealed class DecodingNeed : IDocumentVisitor<BytesToDecode?>
{
    public BytesToDecode? Visit(ReadDocument.Outline outline) => null;

    public BytesToDecode? Visit(ReadDocument.Text text) => null;

    public BytesToDecode? Visit(ReadDocument.Damaged damaged) => null;

    public BytesToDecode? Visit(ReadDocument.OtherEncoding otherEncoding) => new(otherEncoding.Name is { } name ? new EncodingName(name) : null);

    public BytesToDecode? Visit(ReadDocument.BeyondDevice beyondDevice) => null;

    public BytesToDecode? Visit(ReadDocument.NewerVersion newerVersion) => null;

    public BytesToDecode? Visit(ReadDocument.Empty empty) => null;

    public BytesToDecode? Visit(ReadDocument.NeitherFormat neitherFormat) => null;
}
