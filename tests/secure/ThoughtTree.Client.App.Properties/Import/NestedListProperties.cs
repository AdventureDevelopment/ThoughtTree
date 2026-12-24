using CsCheck;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Domain.Properties.Support;

namespace ThoughtTree.Client.App.Properties.Import;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-052")]
[Trait("ADR", "ADR-072")]
public sealed class NestedListProperties
{
    private const int LevelsThatFit = 99;

    private const string Holder = "Holder";

    private const int Samples = 200;

    private static readonly string[] Titles =
    [
        "Plain", "", "-", "--", "---", "- a", "+ a", "* a", "1. a", "2) a", "#", "# a", "> a", "| a", "```", "~~~", "***", "___", "<!-- thoughts -->", "a - b", "2020", " spaced ", "a # b", "\\- a", "1.", "=",
    ];

    private static readonly Dictionary<string, string> WordsShownForNotes = new()
    {
        [""] = "",
        ["One line"] = "One line",
        ["Two\nlines"] = "Two lines",
        ["Apart\n\n\n\ntogether"] = "Apart|together",
        ["\n\nlate"] = "late",
        ["```\ncode"] = "code",
        ["~~~~\ncode\n~~~~"] = "~~~~ code ~~~~",
    };

    private static readonly Gen<IReadOnlyList<ReadableItem>> Deeper =
        Gen.Select(Gen.Int[0, 4], Gen.OneOf(Titles), Gen.OneOf(WordsShownForNotes.Keys.ToArray())).List[1, 14].Select(drafts => (IReadOnlyList<ReadableItem>)Placed(drafts));

    [Fact]
    public void D_204_A_list_in_a_note_reads_with_the_nesting_and_the_texts_of_the_items_it_was_made_from() =>
        Deeper.SampleFixed(
            deeper =>
            {
                var device = new Device().Write("Ideas");
                var chain = Enumerable.Range(0, LevelsThatFit).Select(depth => new ReadableItem(depth, depth == LevelsThatFit - 1 ? Holder : $"Step {depth}", ""));

                device.ImportFileAndExpandAllAsync("Ideas", "deep.opml", OpmlDocument.Write([.. chain, .. deeper])).GetAwaiter().GetResult();

                NoteOutline.Of(device.NoteBlocksOf(Holder)).ShouldBe(deeper.Select(item => (item.Depth - LevelsThatFit + 1, TextOf(item))));
            },
            Samples);

    private static string TextOf(ReadableItem item) => Blocks([new TitleText(item.Title.Trim()).WithoutMarkers().Text, WordsShownForNotes[item.Note]]);

    private static string Blocks(IEnumerable<string> texts) => string.Join('|', texts.Select(Words).Where(words => words.Length > 0));

    private static string Words(string text) => string.Join(' ', text.Split([' ', '\n'], StringSplitOptions.RemoveEmptyEntries));

    private static List<ReadableItem> Placed(List<(int Up, string Title, string Note)> drafts)
    {
        var items = new List<ReadableItem>();
        foreach (var (up, title, note) in drafts)
        {
            var deepest = items.Count == 0 ? LevelsThatFit : items[^1].Depth + 1;
            items.Add(new ReadableItem(Math.Max(LevelsThatFit, deepest - up), title, note));
        }

        return items;
    }

    private sealed class NoteOutline : IBlockVisitor<IEnumerable<(int Level, string Text)>>
    {
        private readonly int level;

        private NoteOutline(int level)
        {
            this.level = level;
        }

        public static List<(int Level, string Text)> Of(IReadOnlyList<NoteBlock> blocks) => blocks.SelectMany(block => block.Accept(new NoteOutline(1))).ToList();

        public IEnumerable<(int Level, string Text)> Visit(NoteBlock.BulletList list) => list.Items.SelectMany(this.ItemsOf);

        public IEnumerable<(int Level, string Text)> Visit(NoteBlock.Paragraph paragraph) => [];

        public IEnumerable<(int Level, string Text)> Visit(NoteBlock.Heading heading) => [];

        public IEnumerable<(int Level, string Text)> Visit(NoteBlock.NumberedList list) => [];

        public IEnumerable<(int Level, string Text)> Visit(NoteBlock.Quote quote) => [];

        public IEnumerable<(int Level, string Text)> Visit(NoteBlock.Table table) => [];

        public IEnumerable<(int Level, string Text)> Visit(NoteBlock.Divider divider) => [];

        private IEnumerable<(int Level, string Text)> ItemsOf(ListItem item)
        {
            var own = item.Blocks.Where(block => block is not NoteBlock.BulletList).Select(block => NoteMarkup.TextOf([block]));
            return item.Blocks.SelectMany(block => block.Accept(new NoteOutline(this.level + 1))).Prepend((this.level, Blocks(own)));
        }
    }
}
