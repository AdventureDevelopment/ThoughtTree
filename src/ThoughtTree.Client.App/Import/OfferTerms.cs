using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed record OfferTerms(ImportPosition Position, TitleText Into, FileEncoding Encoding, SheetReading Reading)
{
    public bool AreRead() => this.Reading switch
    {
        SheetReading.Done => true,
        SheetReading.Again => false,
    };

    public OfferTerms ReadAgain() => this with { Reading = SheetReading.Again };

    public OfferTerms UnfoldEncodings() => this with
    {
        Encoding = this.Encoding.Match(() => this.Encoding, _ => this.Encoding, guess => FileEncoding.GuessedAs(guess.Chosen, guess.Choices, ChoiceList.Unfolded)),
    };

    public override string ToString() => $"{this.Position}, {this.Reading}";
}
