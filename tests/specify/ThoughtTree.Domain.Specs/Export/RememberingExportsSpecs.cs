using LambdaTale;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Specs.Outline;

namespace ThoughtTree.Domain.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-002")]
[Trait("ADR", "ADR-014")]
[Trait("ADR", "ADR-078")]
public sealed class RememberingExportsSpecs
{
    [Scenario]
    public void D_180_An_export_that_arrives_late_does_not_replace_the_format_of_a_later_one()
    {
        var exports = new ExportsOfOneTree();

        "Given 'Ideas', exported on the laptop as Markdown at clock 7"
            .x(() => exports.Receive(new Log().Create(1, "ideas", "Ideas").Export(7, "ideas", ExportFormat.Markdown)));

        "When an export of it as OPML at clock 5 arrives from the phone"
            .x(() => exports.Receive(new Log(Log.Phone).Export(5, "ideas", ExportFormat.Opml)));

        "Then its last format is still Markdown"
            .x(() => exports.LastFormatOf("ideas").ShouldBe(ExportFormat.Markdown));
    }

    [Scenario]
    public void D_180_A_late_export_of_an_item_never_exported_gives_its_last_format()
    {
        var exports = new ExportsOfOneTree();

        "Given 'Ideas' and 'Reading', of which only 'Reading' was exported, at clock 7"
            .x(() => exports.Receive(new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading").Export(7, "reading", ExportFormat.Markdown)));

        "When an export of 'Ideas' as OPML at clock 5 arrives from the phone"
            .x(() => exports.Receive(new Log(Log.Phone).Export(5, "ideas", ExportFormat.Opml)));

        "Then the last format of 'Ideas' is OPML"
            .x(() => exports.LastFormatOf("ideas").ShouldBe(ExportFormat.Opml));

        "And the last format of 'Reading' is still Markdown"
            .x(() => exports.LastFormatOf("reading").ShouldBe(ExportFormat.Markdown));
    }

    [Scenario]
    public void D_180_Of_exports_that_arrive_together_the_one_with_the_highest_clock_is_the_last()
    {
        var exports = new ExportsOfOneTree();

        "Given a tree with 'Ideas'"
            .x(() => exports.Receive(new Log().Create(1, "ideas", "Ideas")));

        "When its export as OPML at clock 9 arrives together with one as Markdown at clock 5"
            .x(() => exports.Receive(new Log(Log.Phone).Export(9, "ideas", ExportFormat.Opml), new Log(Log.Tablet).Export(5, "ideas", ExportFormat.Markdown)));

        "Then its last format is OPML"
            .x(() => exports.LastFormatOf("ideas").ShouldBe(ExportFormat.Opml));
    }

    [Scenario]
    public void D_180_A_late_export_of_another_device_does_not_count_for_this_one()
    {
        var exports = new ExportsOfOneTree();

        "Given 'Ideas' and a later change to it on the laptop, and no export"
            .x(() => exports.Receive(new Log().Create(1, "ideas", "Ideas").Rename(7, "ideas", "Plans")));

        "When an export of it at clock 5 arrives from the phone"
            .x(() => exports.Receive(new Log(Log.Phone).Export(5, "ideas", ExportFormat.Opml)));

        "Then the phone has exported and the laptop has not"
            .x(() =>
            {
                exports.HasExportFrom(Log.Phone).ShouldBeTrue();
                exports.HasExportFrom(Log.Laptop).ShouldBeFalse();
            });
    }

    [Scenario]
    public void D_180_The_latest_export_of_an_item_is_the_one_with_the_highest_clock()
    {
        var exports = new ExportsOfOneTree();

        "Given 'Ideas', and an export of it as Markdown"
            .x(() => exports.Receive(new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading").Export(3, "ideas", ExportFormat.Markdown)));

        "When the user exports it as OPML"
            .x(() => exports.Receive(new Log().Export(4, "ideas", ExportFormat.Opml)));

        "Then its latest export is OPML"
            .x(() => exports.LastFormatOf("ideas").ShouldBe(ExportFormat.Opml));

        "And 'Reading' has no export"
            .x(() => exports.LastFormatOf("reading").ShouldBeNull());
    }

    [Scenario]
    public void D_180_A_device_knows_whether_it_has_exported_before()
    {
        var exports = new ExportsOfOneTree();

        "Given a tree with 'Ideas'"
            .x(() => exports.Receive(new Log().Create(1, "ideas", "Ideas")));

        "When the laptop exports 'Ideas'"
            .x(() => exports.Receive(new Log().Export(2, "ideas", ExportFormat.Markdown)));

        "Then the laptop has exported and the phone has not"
            .x(() =>
            {
                exports.HasExportFrom(Log.Laptop).ShouldBeTrue();
                exports.HasExportFrom(Log.Phone).ShouldBeFalse();
            });
    }
}
