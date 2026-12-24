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

    internal virtual ImportPlan? ChosenPlan => null;

    internal virtual HeadingChoice Headings => HeadingChoice.TurnIntoItems;

    public abstract TResult Match<TResult>(Func<ImportOffer, TResult> ready, Func<ImportOffer, HeadingQuestion, TResult> asksAboutHeadings, Func<Refusal, TResult> refused);

    public virtual ImportSheet Choose(HeadingChoice choice) => this;

    public virtual ImportSheet UnfoldEncodings() => this;

    public virtual bool MayImport() => false;

    internal static ImportSheet Ready(ChosenFileName file, TitleText target, ImportOffer offer) => new ReadySheet(file, target, offer);

    internal static ImportSheet AskingAboutHeadings(ChosenFileName file, TitleText target, ImportOffer offer, HeadingQuestion question) => new QuestionSheet(file, target, offer, question);

    internal static ImportSheet Refused(ChosenFileName file, TitleText target, Refusal refusal) => new RefusedSheet(file, target, refusal);

    internal virtual ImportSheet ReadAgain() => this;

    private sealed record ReadySheet(ChosenFileName File, TitleText Target, ImportOffer Offer) : ImportSheet(File, Target)
    {
        internal override ImportPlan ChosenPlan => this.Offer.Plan;

        public override TResult Match<TResult>(Func<ImportOffer, TResult> ready, Func<ImportOffer, HeadingQuestion, TResult> asksAboutHeadings, Func<Refusal, TResult> refused) => ready(this.Offer);

        public override ImportSheet UnfoldEncodings() => this with { Offer = this.Offer.UnfoldEncodings() };

        public override bool MayImport() => this.Offer.IsRead();

        public override string ToString() => $"Ready: {this.Offer}";

        internal override ImportSheet ReadAgain() => this with { Offer = this.Offer.ReadAgain() };
    }

    private sealed record QuestionSheet(ChosenFileName File, TitleText Target, ImportOffer Offer, HeadingQuestion Question) : ImportSheet(File, Target)
    {
        internal override ImportPlan ChosenPlan => this.Question.PlanOf(this.Question.Chosen);

        internal override HeadingChoice Headings => this.Question.Chosen;

        public override TResult Match<TResult>(Func<ImportOffer, TResult> ready, Func<ImportOffer, HeadingQuestion, TResult> asksAboutHeadings, Func<Refusal, TResult> refused) => asksAboutHeadings(this.Offer, this.Question);

        public override ImportSheet Choose(HeadingChoice choice) => this with { Question = this.Question with { Chosen = choice }, Offer = this.Offer with { Plan = this.Question.PlanOf(choice) } };

        public override ImportSheet UnfoldEncodings() => this with { Offer = this.Offer.UnfoldEncodings() };

        public override bool MayImport() => this.Offer.IsRead();

        public override string ToString() => $"Asks about {this.Question.Headings.Value} headings: {this.Offer}";

        internal override ImportSheet ReadAgain() => this with { Offer = this.Offer.ReadAgain() };
    }

    private sealed record RefusedSheet(ChosenFileName File, TitleText Target, Refusal Refusal) : ImportSheet(File, Target)
    {
        public override TResult Match<TResult>(Func<ImportOffer, TResult> ready, Func<ImportOffer, HeadingQuestion, TResult> asksAboutHeadings, Func<Refusal, TResult> refused) => refused(this.Refusal);

        public override string ToString() => $"Refused: {this.Refusal}";
    }
}
