using System.Text;
using ThoughtTree.Client.App.Export.Formats;

namespace ThoughtTree.Client.App.Specs.Support;

internal static class ReadFile
{
    public static ReadDocument Of(string text) => Of(Encoding.UTF8.GetBytes(text));

    public static ReadDocument Of(byte[] content) => ReadableDocument.Reading(content).OfType<ReadDocument>().Single();

    public static string Items(ReadDocument document) => Shown(document switch
    {
        ReadDocument.Outline outline => outline.Items,
        ReadDocument.Damaged damaged => damaged.Items,
        _ => throw new ShouldAssertException($"{document} holds no items."),
    });

    public static string LeftOut(ReadDocument document) => string.Join(", ", (document switch
    {
        ReadDocument.Outline outline => outline.LeftOut,
        ReadDocument.Text text => text.LeftOut,
        ReadDocument.Damaged damaged => damaged.LeftOut,
        _ => throw new ShouldAssertException($"{document} leaves nothing out."),
    }).Select(detail => $"{detail.Kind.Text} {detail.Items.Value}"));

    private static string Shown(IReadOnlyList<ReadableItem> items) => string.Join('\n', items.Select(item => $"{item.Depth} {item.Title}: {item.Note}"));
}
