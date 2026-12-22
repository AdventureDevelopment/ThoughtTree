using System.Text;
using LambdaTale;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-052")]
public sealed class NamingTheFileSpecs
{
    private const int LongestNameInBytes = 255;

    [Scenario]
    public void D_180_The_file_is_named_after_the_item_and_marked_as_unencrypted()
    {
        string[] titles = [];
        string[] names = [];

        "Given titles with formatting, an emoji, and characters a file name cannot hold or that would disguise it"
            .x(() => titles = ["The product", "Export/Import: how?", "**Bold** plan", "📥 Inbox", "..hidden", "evil\u202Etxt"]);

        "When a file is named after each of them"
            .x(() => names = NamesOf(titles));

        "Then each name keeps what is safe and says UNENCRYPTED"
            .x(() => names.ShouldBe(
            [
                "The-product-UNENCRYPTED.md", "Export-Import-how-UNENCRYPTED.md", "Bold-plan-UNENCRYPTED.md", "📥-Inbox-UNENCRYPTED.md", "hidden-UNENCRYPTED.md",
                "eviltxt-UNENCRYPTED.md",
            ]));
    }

    [Scenario]
    public void D_180_A_title_that_leaves_nothing_for_a_name_gives_a_general_one()
    {
        string[] names = [];

        "When files are named after an empty title and after '???'"
            .x(() => names = NamesOf("", "???"));

        "Then both are named 'Thought'"
            .x(() => names.ShouldBe(["Thought-UNENCRYPTED.md", "Thought-UNENCRYPTED.md"]));
    }

    [Scenario]
    public void D_180_A_long_title_is_cut_between_whole_characters_so_that_the_name_fits_every_file_system()
    {
        ReadableFileName name = default;

        "When a file is named after a title of one hundred family emojis"
            .x(() => name = ReadableFileName.Of(new TitleText(string.Concat(Enumerable.Repeat("👨‍👩‍👧", 100))), FormatChoice.Opml));

        "Then the name has at most 255 bytes and ends with the mark and the ending"
            .x(() =>
            {
                Encoding.UTF8.GetByteCount(name.Text).ShouldBeLessThanOrEqualTo(LongestNameInBytes);
                name.Text.ShouldEndWith("👨‍👩‍👧-UNENCRYPTED.opml");
            });
    }

    private static string[] NamesOf(params string[] titles) =>
        [.. titles.Select(title => ReadableFileName.Of(new TitleText(title), FormatChoice.Markdown).Text)];
}
