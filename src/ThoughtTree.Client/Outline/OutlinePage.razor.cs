using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

/// <summary>The outline screen: the tree's name at the top (D-115), its lines, the bottom bar and, while a title is edited, the editing toolbar (D-52, D-54, D-91).</summary>
public sealed partial class OutlinePage
{
    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private static void Act(Action action) => action();
}
