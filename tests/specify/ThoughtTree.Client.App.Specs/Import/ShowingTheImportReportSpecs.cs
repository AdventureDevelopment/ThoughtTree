using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-032")]
[Trait("ADR", "ADR-052")]
public sealed class ShowingTheImportReportSpecs
{
    [Scenario]
    public void D_204_What_was_left_out_is_kept_in_a_report_at_the_end_of_the_branch()
    {
        var device = new Device();

        "Given 'Ideas' with 'Draft' inside"
            .x(() => device.Write("Ideas", "  Draft"));

        "When the user imports a file with details ThoughtTree has no place for, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "plan.opml", """<opml><body><outline text="Plan" created="1"><outline text="Step" created="2" color="red"/></outline></body></opml>"""));

        "Then the report is the last item inside the imported one"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Plan\n    - Step\n    - Report\n  - Draft"));

        "And it names the file and each kind with its count"
            .x(() => device.StoredNoteOf("Report").ShouldBe("From plan.opml\n\nLeft out:\n\n- created: 2\n- color: 1"));
    }

    [Scenario]
    public void D_204_A_damaged_file_brings_what_was_read_and_the_report_says_that_the_rest_is_missing()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports a file that breaks off in its fourth item, with two items at the top, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "cut.opml", """<opml><body><outline text="One"><outline text="Inside"/></outline><outline text="Two"><outline text="Hal"""));

        "Then the items read whole are in, inside one named after the file"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - cut\n    - One\n      - Inside\n    - Two\n    - Report"));

        "And the report counts the items of the file"
            .x(() => device.StoredNoteOf("Report").ShouldBe("From cut.opml\n\nDamaged after 3"));
    }

    [Scenario]
    public void D_204_The_report_names_at_most_50_kinds()
    {
        var device = new Device();
        var details = string.Concat(Enumerable.Range(1, 53).Select(number => $" d{number}=\"x\""));

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports a file with 53 kinds of details, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "plan.opml", $"<opml><body><outline text=\"Plan\"{details}/></body></opml>"));

        "Then the report names 50 and counts the rest"
            .x(() => device.StoredNoteOf("Report").ShouldEndWith("- d50: 1\n- 3 more"));
    }

    [Scenario]
    public void Names_from_the_file_are_shortened_and_shown_as_plain_text_in_the_report()
    {
        var device = new Device();
        var longKind = new string('k', 60);

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports a file named with Markdown signs, with a kind of detail of 60 letters, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "[x](https://evil.example).opml", $"<opml><body><outline text=\"Plan\" {longKind}=\"1\"/></body></opml>"));

        "Then the report holds no link and a short name"
            .x(() => device.StoredNoteOf("Report").ShouldBe($"From \\[x\\](https://evil.example).opml\n\nLeft out:\n\n- {longKind[..40]}…: 1"));
    }

    [Scenario]
    public void D_204_The_message_says_that_a_report_was_kept()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports a file with a detail left out"
            .x(async () => await device.ImportFileAsync("Ideas", "plan.opml", """<opml><body><outline text="Plan" created="1"/></body></opml>"""));

        "Then the message counts the items of the file and names the report"
            .x(() => device.Message!.TextOf(_ => "", _ => "", _ => "", () => "", message => $"{message.Imported.Value}, {message.Report}").ShouldBe("1, InTheBranch"));
    }
}
