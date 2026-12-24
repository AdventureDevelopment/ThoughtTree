namespace ThoughtTree.Client.App.Export.Formats;

internal interface IDocumentVisitor<out TResult>
{
    public TResult Visit(ReadDocument.Outline outline);

    public TResult Visit(ReadDocument.Text text);

    public TResult Visit(ReadDocument.Damaged damaged);

    public TResult Visit(ReadDocument.OtherEncoding otherEncoding);

    public TResult Visit(ReadDocument.BeyondDevice beyondDevice);

    public TResult Visit(ReadDocument.NewerVersion newerVersion);

    public TResult Visit(ReadDocument.Empty empty);

    public TResult Visit(ReadDocument.NeitherFormat neitherFormat);
}
