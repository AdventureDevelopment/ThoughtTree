using System.Text;
using CsCheck;
using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.Properties.Support;
using ThoughtTree.Domain.Properties.Support;

namespace ThoughtTree.Client.App.Properties.Formats;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-052")]
public sealed class UntrustedFileProperties
{
    private static readonly string[] Pieces =
    [
        "<opml>", "</opml>", "<body>", "</body>", "<head>", "</head>", "<outline text=\"a\">", "<outline/>", "</outline>", "<outline text='", "<?xml version=\"1.0\"?>", "<?xml version='1.0' encoding='x'?>",
        "<!DOCTYPE opml [<!ENTITY e \"e\">]>", "<!DOCTYPE opml ", "&e;", "&#0;", "<![CDATA[", "]]>", "<!--", "-->", "---\n", "thoughttree-document: 1\n", "a: b\n", "# a\n", "- a\n", "<!-- thoughts -->\n", "```\n",
        "\n", " ", "\0", "\uFEFF", "ü", "\uD83D",
    ];

    private static readonly byte[][] FileStarts = [[], [0xFF, 0xFE], [0xFE, 0xFF], [0xEF, 0xBB, 0xBF], [.. "<?xml version='1.0' encoding='shift_jis'?>"u8], [.. "<opml><body>"u8], [.. "---\n"u8]];

    [Fact]
    public void Any_bytes_give_one_answer_and_never_an_exception() =>
        Gen.Select(Gen.OneOf(FileStarts), Gen.Byte.Array[0, 60]).SampleFixed(file => AssertOneAnswer([.. file.Item1, .. file.Item2]));

    [Fact]
    public void Pieces_of_both_formats_in_any_order_give_one_answer_and_never_an_exception() =>
        Gen.OneOf(Pieces).Array[0, 14].SampleFixed(pieces => AssertOneAnswer(Encoding.UTF8.GetBytes(string.Concat(pieces))));

    [Fact]
    public void An_OPML_file_cut_anywhere_gives_the_first_items_whole() =>
        Gen.Select(BranchGen.Any, Gen.Double[0, 1]).SampleFixed(cut =>
        {
            var (branch, share) = cut;
            var file = Encoding.UTF8.GetBytes(OpmlDocument.Write(branch));
            var read = Read(file[..(int)(file.Length * share)]);

            ItemsOf(read).ShouldBe(branch.Take(ItemsOf(read).Count));
        });

    [Fact]
    public void Nesting_in_any_file_goes_down_one_level_at_a_time() =>
        Gen.OneOf(Pieces).Array[0, 14].SampleFixed(pieces =>
        {
            var items = ItemsOf(Read(Encoding.UTF8.GetBytes("<opml><body>" + string.Concat(pieces))));

            items.Prepend(new ReadableItem(-1, "", "")).Zip(items).ShouldAllBe(pair => pair.Second.Depth >= 0 && pair.Second.Depth <= pair.First.Depth + 1);
        });

    private static void AssertOneAnswer(byte[] content) => Read(content).ShouldNotBeNull();

    private static ReadDocument Read(byte[] content) => ReadableDocument.Reading(content).ReadToTheEnd();

    private static IReadOnlyList<ReadableItem> ItemsOf(ReadDocument document) => document switch
    {
        ReadDocument.Outline outline => outline.Items,
        ReadDocument.Damaged damaged => damaged.Items,
        _ => [],
    };
}
