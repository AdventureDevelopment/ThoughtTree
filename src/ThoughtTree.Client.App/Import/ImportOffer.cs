using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record ImportOffer
{
    private const int MostItemsInASmallFile = 500;

    private readonly OfferTerms terms;

    internal ImportOffer(ImportPlan plan, OfferTerms terms)
    {
        this.Plan = plan;
        this.terms = terms;
    }

    public ImportPlan Plan { get; }

    public ImportPosition Position => this.terms.Position;

    public TitleText Into => this.terms.Into;

    public FileEncoding Encoding => this.terms.Encoding;

    public bool IsPlain() =>
        !this.Plan.HasReport() && !this.IsLarge() && this.Position is not ImportPosition.LastAbove && this.Encoding.Match(() => true, _ => false, _ => false);

    public bool IsLarge() => this.Plan.Imported.Value > MostItemsInASmallFile;

    public override string ToString() => $"{this.Plan}, {this.terms}";
}
