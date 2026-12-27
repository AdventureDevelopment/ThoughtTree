using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.Trial.App.Parts.Logging;

namespace ThoughtTree.Client.Trial.Parts.Logging;

public sealed partial class LogButtons : FluxorComponent
{
    [Inject]
    private IState<LogText> LogText { get; set; } = default!;

    [Inject]
    private IDispatcher Dispatcher { get; set; } = default!;

    [Inject]
    private IStringLocalizer<LogTexts> Texts { get; set; } = default!;

    private string CopyText => this.LogText.Value.Copy switch
    {
        LogCopy.NotMade => this.Texts[LogTexts.CopyLog],
        LogCopy.Made => this.Texts[LogTexts.Copied],
    };

    private void Copy() => this.Dispatcher.Dispatch(new LogCopyAsked());

    private void Clear() => this.Dispatcher.Dispatch(new LogClearAsked());
}
