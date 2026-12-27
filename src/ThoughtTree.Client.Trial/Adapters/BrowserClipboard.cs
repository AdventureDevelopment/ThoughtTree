using ThoughtTree.Client.Trial.App.Parts.Logging;

namespace ThoughtTree.Client.Trial.Adapters;

public sealed class BrowserClipboard(PageScript script) : IClipboard
{
    private readonly PageScript script = script;

    public async Task<ClipboardAnswer> Write(LogText text) =>
        await this.script.AskAndWait<bool>("writeToClipboard", text.ToString()).ConfigureAwait(true) ? ClipboardAnswer.Written : ClipboardAnswer.Refused;
}
