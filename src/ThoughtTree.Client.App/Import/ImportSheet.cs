using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public abstract record ImportSheet
{
    private protected ImportSheet(ChosenFileName file, TitleText target)
    {
        this.File = file;
        this.Target = target;
    }

    public ChosenFileName File { get; }

    public TitleText Target { get; }

    public virtual ImportOffer? Offer => null;

    internal virtual HeadingChoice Headings => HeadingChoice.TurnIntoItems;

    internal IReadOnlyList<EncodingChoice> EncodingChoices => this.Offer?.Encoding.Match<IReadOnlyList<EncodingChoice>>(() => [], _ => [], guess => guess.Choices) ?? [];

    public abstract TResult Match<TResult>(Func<ImportOffer, TResult> ready, Func<ImportOffer, HeadingQuestion, TResult> asksAboutHeadings, Func<Refusal, TResult> refused);

    public virtual ImportSheet Choose(HeadingChoice choice) => this;

    public virtual ImportSheet UnfoldEncodings() => this;

    public virtual bool MayImport() => false;

    internal static ImportSheet Ready(ChosenFileName file, TitleText target, OfferTerms terms, ImportPlan plan) => new ReadySheet(file, target, terms, plan);

    internal static ImportSheet AskingAboutHeadings(ChosenFileName file, TitleText target, OfferTerms terms, HeadingQuestion question) => new QuestionSheet(file, target, terms, question);

    internal static ImportSheet Refused(ChosenFileName file, TitleText target, Refusal refusal) => new RefusedSheet(file, target, refusal);

    internal virtual ImportSheet ReadAgain() => this;

    private abstract record OfferingSheet : ImportSheet
    {
        private protected OfferingSheet(ChosenFileName file, TitleText target, OfferTerms terms)
            : base(file, target)
        {
            this.Terms = terms;
        }

        public sealed override ImportOffer Offer => new(this.ChosenPlan, this.Terms);

        protected abstract ImportPlan ChosenPlan { get; }

        protected OfferTerms Terms { get; init; }

        public sealed override ImportSheet UnfoldEncodings() => this with { Terms = this.Terms.UnfoldEncodings() };

        public sealed override bool MayImport() => this.Terms.AreRead();

        internal sealed override ImportSheet ReadAgain() => this with { Terms = this.Terms.ReadAgain() };
    }

    private sealed record ReadySheet(ChosenFileName File, TitleText Target, OfferTerms Terms, ImportPlan Plan) : OfferingSheet(File, Target, Terms)
    {
        protected override ImportPlan ChosenPlan => this.Plan;

        public override TResult Match<TResult>(Func<ImportOffer, TResult> ready, Func<ImportOffer, HeadingQuestion, TResult> asksAboutHeadings, Func<Refusal, TResult> refused) => ready(this.Offer);

        public override string ToString() => $"Ready: {this.Offer}";
    }

    private sealed record QuestionSheet(ChosenFileName File, TitleText Target, OfferTerms Terms, HeadingQuestion Question) : OfferingSheet(File, Target, Terms)
    {
        internal override HeadingChoice Headings => this.Question.Chosen;

        protected override ImportPlan ChosenPlan => this.Question.PlanOf(this.Question.Chosen);

        public override TResult Match<TResult>(Func<ImportOffer, TResult> ready, Func<ImportOffer, HeadingQuestion, TResult> asksAboutHeadings, Func<Refusal, TResult> refused) => asksAboutHeadings(this.Offer, this.Question);

        public override ImportSheet Choose(HeadingChoice choice) => this with { Question = this.Question with { Chosen = choice } };

        public override string ToString() => $"Asks about {this.Question.Headings.Value} headings: {this.Offer}";
    }

    private sealed record RefusedSheet(ChosenFileName File, TitleText Target, Refusal Refusal) : ImportSheet(File, Target)
    {
        public override TResult Match<TResult>(Func<ImportOffer, TResult> ready, Func<ImportOffer, HeadingQuestion, TResult> asksAboutHeadings, Func<Refusal, TResult> refused) => refused(this.Refusal);

        public override string ToString() => $"Refused: {this.Refusal}";
    }
}
