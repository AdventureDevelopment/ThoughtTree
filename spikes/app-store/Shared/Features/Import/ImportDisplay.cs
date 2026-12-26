using AppStore.Shared.Display;

namespace AppStore.Shared.Features.Import;

public static class ImportDisplay
{
    public static ImportView? Progress(ImportState import) => import switch
    {
        ReadingFile => new ImportView("Reading the file", true),
        Preparing step => new ImportView($"Preparing {step.Prepared.Count:N0} of {step.Count:N0}", true),
        HangingIn => new ImportView("Adding to the tree", false),
        _ => null,
    };
}
