using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

internal static class ImportBounds
{
    public static Refusal TooManyItems { get; } = Refusal.TooManyItems(new ItemCount(DocumentBounds.MostItems));

    public static Refusal TooLarge(ByteCount size) => Refusal.TooLarge(size, new ByteCount(DocumentBounds.MostBytes));
}
