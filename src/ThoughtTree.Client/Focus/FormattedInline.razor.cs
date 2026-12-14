using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Focus;

public sealed partial class FormattedInline
{
    [Parameter]
    [EditorRequired]
    public IReadOnlyList<InlineText> Parts { get; set; } = [];

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private string PictureText(InlineText picture) => this.Texts[OutlineTexts.PictureAt, picture.Text];
}
