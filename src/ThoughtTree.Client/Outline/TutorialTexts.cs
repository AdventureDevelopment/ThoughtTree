using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed class TutorialTexts
{
    public const string Outline = nameof(Outline);

    public static TutorialTree Tree(IStringLocalizer<TutorialTexts> texts) => TutorialTree.Parse(texts[Outline].Value);
}
