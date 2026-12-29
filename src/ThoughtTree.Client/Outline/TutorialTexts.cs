using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed class TutorialTexts
{
    public const string Document = nameof(Document);

    public static Tutorial Tree(IStringLocalizer<TutorialTexts> texts) => Tutorial.From(new NoteText(texts[Document].Value));
}
