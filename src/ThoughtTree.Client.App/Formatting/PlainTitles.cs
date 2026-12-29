using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Formatting;

public static class PlainTitles
{
    public static TitleText WithoutMarkers(this TitleText title) => new(InlinePlainText.Of(MarkdownReader.TitleParts(title)));

    internal static TitleText Of(Title title) => TitleText.From(title).WithoutMarkers();
}
