using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.Localization;

namespace ThoughtTree.Client.General;

public sealed class FeatureTextView : ComponentBase
{
    [Parameter]
    [EditorRequired]
    public FeatureText Text { get; set; } = default!;

    [Inject]
    private IStringLocalizerFactory Texts { get; set; } = default!;

    protected override void BuildRenderTree(RenderTreeBuilder builder) => builder.AddContent(0, this.InTheLanguage(this.Text));

    private string InTheLanguage(FeatureText text) => this.Texts.Create(text.Texts)[text.Key, [.. text.Values.Select(this.ValueInTheLanguage)]];

    private object ValueInTheLanguage(object value) => value is FeatureText text ? this.InTheLanguage(text) : value;
}
