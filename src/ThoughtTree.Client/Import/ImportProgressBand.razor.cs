using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Import;

public sealed partial class ImportProgressBand : IDisposable
{
    private ImportRun? watched;

    [Parameter]
    [EditorRequired]
    public ImportRun? Run { get; set; }

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private IStringLocalizer<ImportTexts> Texts { get; set; } = default!;

    private bool IsShown => this.Run?.ShowsItself() ?? false;

    private bool IsCounted => this.Run?.Phase is ImportPhase.Adding;

    private string Activity => this.Run is { } run ? this.ActivityOf(run) : "";

    private string CountSoFar => this.Run is { Phase: ImportPhase.Adding } run ? this.Texts[ImportTexts.AddedSoFar, run.Progress.Done.Value, run.Progress.Total.Value] : "";

    public void Dispose() => this.Watch(null);

    protected override void OnParametersSet() => this.Watch(this.Run);

    private string ActivityOf(ImportRun run) => run.Phase switch
    {
        ImportPhase.Choosing or ImportPhase.Reading or ImportPhase.ReadingAgain or ImportPhase.Waiting => this.Texts[ImportTexts.ReadingFile, run.File.Text],
        ImportPhase.Adding => this.Texts[ImportTexts.Adding],
    };

    private void Watch(ImportRun? run)
    {
        if (this.watched is not null)
        {
            this.watched.Changed -= this.DrawAgain;
        }

        this.watched = run;
        if (run is not null)
        {
            run.Changed += this.DrawAgain;
        }
    }

    private void DrawAgain() => _ = this.InvokeAsync(this.StateHasChanged);
}
