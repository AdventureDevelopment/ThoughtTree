using System.Text;

namespace ThoughtTree.Client.Specs.Support;

public static class ImportSamples
{
    public const string Product = """
        ---
        thoughttree-document: 1
        ---

        # The product

        Hierarchical thought organizer

        ## Export

        ## Sync
        """;

    public const string Notes = "Before\n\n# One\n\ntext\n\n# Two\n";

    public const string Damaged = """<opml><body><outline text="The product" created="1"><outline text="Export" created="2"/><outline text="Syn""";

    public static byte[] InWindows1252 { get; } = Encoding.Latin1.GetBytes("# Gr\u00FC\u00DFe aus Z\u00FCrich\n\nIm Caf\u00E9\n");

    public static byte[] OpmlInWindows1252 { get; } =
        Encoding.Latin1.GetBytes("<?xml version=\"1.0\" encoding=\"windows-1252\"?><opml><body><outline text=\"Gr\u00FC\u00DFe\"/></body></opml>");

    public static string Large(int inside) =>
        $"<opml><body><outline text=\"Archive\">{string.Concat(Enumerable.Range(1, inside).Select(number => $"<outline text=\"Thought {number}\"/>"))}</outline></body></opml>";

    public static string WithALongNote { get; } =
        $"<opml><body><outline text=\"Archive\" color=\"red\"><outline text=\"Meeting notes\" created=\"1\" _note=\"{string.Join("&#10;&#10;", Enumerable.Repeat(string.Join(' ', Enumerable.Repeat("words", 100)), 100))}\"/></outline></body></opml>";

    public static string Deep(int steps) =>
        $"<opml><body>{string.Concat(Enumerable.Range(1, steps).Select(number => $"<outline text=\"Step {number}\">"))}{string.Concat(Enumerable.Repeat("</outline>", steps))}</body></opml>";
}
