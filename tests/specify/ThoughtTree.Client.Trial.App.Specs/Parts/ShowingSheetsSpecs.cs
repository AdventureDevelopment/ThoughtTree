using LambdaTale;
using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Client.Trial.App.Specs.Support;

namespace ThoughtTree.Client.Trial.App.Specs.Parts;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ShowingSheetsSpecs
{
    private static readonly SheetName Ready = new("ready");

    private static readonly SheetName Later = new("later");

    private Writer user = default!;

    [Background]
    public void Background() =>
        "Given a tree with one item"
            .x(async () => this.user = await Writer.Of("Paper"));

    [Scenario]
    public void A_sheet_that_arrives_shows()
    {
        "When a sheet arrives"
            .x(() => this.user.Tell(new SheetArrived(Ready)));

        "Then it shows"
            .x(() => this.user.Sheet.ShouldBe(Ready));
    }

    [Scenario]
    public void A_sheet_that_arrives_waits_while_somebody_writes()
    {
        "Given the title of the item is open"
            .x(() => this.user.Open("Paper"));

        "When a sheet arrives"
            .x(() => this.user.Tell(new SheetArrived(Ready)));

        "Then it does not show yet"
            .x(() => this.user.Sheet.ShouldBeNull());
    }

    [Scenario]
    public void A_waiting_sheet_shows_when_the_writing_is_done()
    {
        "Given a sheet that waits for an open line"
            .x(() => { this.user.Open("Paper"); this.user.Tell(new SheetArrived(Ready)); });

        "When the user leaves the line"
            .x(() => this.user.Leave());

        "Then the sheet shows"
            .x(() => this.user.Sheet.ShouldBe(Ready));
    }

    [Scenario]
    public void Sheets_show_in_the_order_they_arrived()
    {
        "Given two sheets that arrived one after the other"
            .x(() => { this.user.Tell(new SheetArrived(Ready)); this.user.Tell(new SheetArrived(Later)); });

        "When the user closes the first"
            .x(() => this.user.Tell(new SheetClosed(Ready)));

        "Then the second shows"
            .x(() => this.user.Sheet.ShouldBe(Later));
    }
}
