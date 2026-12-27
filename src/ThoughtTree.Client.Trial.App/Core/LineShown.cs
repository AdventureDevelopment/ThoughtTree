namespace ThoughtTree.Client.Trial.App.Core;

public sealed record LineShown(LineName Name, DraftText Draft)
{
    public ElementId Element => ElementId.Of(this.Name);

    public UserEvent WhenTyped(DraftText typed) => typed.EndsLineAfter(this.Draft)
        ? new LineEntered(this.Name, TitleLimit.Cut(this.Draft, typed.WithoutLineBreak()))
        : new LineTyped(this.Name, TitleLimit.Cut(this.Draft, typed.OnOneLine()));

    public UserEvent WhenCancelled() => new LineCancelled(this.Name);

    public UserEvent WhenLeft() => new LineLeft(this.Name);
}
