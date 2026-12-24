using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.Adapters;

public sealed record ChosenFileReport(string? Name, long Size, byte[]? Content)
{
    public static ChosenFileReport Closed { get; } = new(null, 0, null);

    public ChosenFile ToFile()
    {
        if (this.Name is null)
        {
            return ChosenFile.Closed;
        }

        var name = new ChosenFileName(this.Name);
        if (this.Size > DocumentBounds.MostBytes)
        {
            return ChosenFile.TooLarge(name, new ByteCount(this.Size));
        }

        return this.Content is { } content ? ChosenFile.Of(name, content) : ChosenFile.NotHandedOver(name);
    }

    public override string ToString() => $"File of {this.Size} bytes";
}
