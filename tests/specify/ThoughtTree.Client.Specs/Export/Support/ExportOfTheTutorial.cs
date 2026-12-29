using ThoughtTree.Client.App.Export;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial class TutorialOnTheDevice
{
    public Task<string> ExportAsync()
    {
        this.screen.SelectFirst();
        OfferedInTheItemMenu.Choose(this.screen, ExportParts.Open);
        this.app.Give(new ChooseFormat(FormatChoice.Markdown));
        this.app.Give(new ConfirmWarning());
        this.app.Give(new SaveExport());
        return Task.FromResult(this.files.Content);
    }
}
