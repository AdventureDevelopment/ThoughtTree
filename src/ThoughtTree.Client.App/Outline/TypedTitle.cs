using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

internal readonly record struct TypedTitle(TitleText Text, TitleEntry Entry)
{
    public static TypedTitle Of(TitleText draft) => draft.WithoutLineBreaks() is var withoutLineBreaks && withoutLineBreaks == draft
        ? new(draft, TitleEntry.Typing)
        : new(withoutLineBreaks, TitleEntry.Confirmed);
}
