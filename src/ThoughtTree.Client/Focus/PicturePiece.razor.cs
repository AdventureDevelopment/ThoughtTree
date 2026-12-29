using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Focus;

public sealed partial class PicturePiece
{
    [Parameter]
    [EditorRequired]
    public InlineText.Picture Picture { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private string Text => this.Texts[OutlineTexts.PictureAt, this.Picture.Address];
}
