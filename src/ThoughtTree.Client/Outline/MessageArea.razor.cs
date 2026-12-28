using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Parts.Message;
using ThoughtTree.Client.General;

namespace ThoughtTree.Client.Outline;

public sealed partial class MessageArea
{
    [Inject]
    private MessageDisplay Display { get; set; } = default!;

    [Inject]
    private MessageWordings Wordings { get; set; } = default!;

    private bool ShowsMessage => this.Display.Message is not null;

    private FeatureText MessageText => this.Wordings.Of(this.Display.Message!);
}
