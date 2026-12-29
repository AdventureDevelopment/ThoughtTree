using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Tags;

namespace ThoughtTree.Client.Tags;

public sealed partial class TagsSheetView
{
    [Inject]
    private TagsDisplay Display { get; set; } = default!;

    [Inject]
    private IStringLocalizer<TagsTexts> Texts { get; set; } = default!;

    private bool IsOpen => this.Display.IsOpen();
}
