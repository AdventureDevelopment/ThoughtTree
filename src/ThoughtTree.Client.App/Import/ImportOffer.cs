using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record ImportOffer(ImportPlan Plan, ImportPosition Position, TitleText Into, FileEncoding Encoding, SheetReading Reading)
{
    private const int MostItemsDrawnAtOnce = 500;

    public bool IsPlain() =>
        !this.Plan.HasReport() && !this.StandsStillToDraw() && this.Position is not ImportPosition.LastAbove && this.Encoding.Match(() => true, _ => false, _ => false);

    public bool StandsStillToDraw() => DrawsMany(this.Plan, this.Position);

    public bool IsRead() => this.Reading switch
    {
        SheetReading.Done => true,
        SheetReading.Again => false,
    };

    public override string ToString() => $"{this.Plan}, {this.Position}, {this.Reading}";

    internal static bool DrawsMany(ImportPlan plan, ImportPosition position) => plan.Imported.Value > MostItemsDrawnAtOnce && position switch
    {
        ImportPosition.First or ImportPosition.LastAbove => true,
        ImportPosition.LastInCollapsed => false,
    };

    internal ImportOffer ReadAgain() => this with { Reading = SheetReading.Again };

    internal ImportOffer UnfoldEncodings() => this with
    {
        Encoding = this.Encoding.Match(() => this.Encoding, _ => this.Encoding, guess => FileEncoding.GuessedAs(guess.Chosen, guess.Choices, ChoiceList.Unfolded)),
    };
}
