using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record ImportOffer(ImportPlan Plan, ImportPosition Position, TitleText Into, FileEncoding Encoding, SheetReading Reading)
{
    private const int MostItemsInASmallFile = 500;

    public bool IsPlain() =>
        !this.Plan.HasReport() && !this.IsLarge() && this.Position is not ImportPosition.LastAbove && this.Encoding.Match(() => true, _ => false, _ => false);

    public bool IsLarge() => this.Plan.Imported.Value > MostItemsInASmallFile;

    public bool IsRead() => this.Reading switch
    {
        SheetReading.Done => true,
        SheetReading.Again => false,
    };

    public override string ToString() => $"{this.Plan}, {this.Position}, {this.Reading}";

    internal ImportOffer ReadAgain() => this with { Reading = SheetReading.Again };

    internal ImportOffer UnfoldEncodings() => this with
    {
        Encoding = this.Encoding.Match(() => this.Encoding, _ => this.Encoding, guess => FileEncoding.GuessedAs(guess.Chosen, guess.Choices, ChoiceList.Unfolded)),
    };
}
