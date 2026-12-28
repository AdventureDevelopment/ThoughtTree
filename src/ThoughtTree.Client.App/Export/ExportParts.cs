using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed class ExportParts : IAppPart
{
    public static SheetName Sheet { get; } = SheetName.Of("export");

    public void Register(PartsRegistry parts) => parts
        .Hears(typeof(ChosenExportSlice), typeof(OpeningAnExport), typeof(ChoosingAFormat), typeof(ConfirmingTheWarning), typeof(ExplainingTheWarning))
        .Hears(typeof(ConfirmingAnExport), typeof(SavingAFile), typeof(KeepingARecord), typeof(RecordingAnExport))
        .Services
        .AddSingleton(services => new ExportDisplay(services.GetRequiredService<IState<ChosenExport>>(), services.GetRequiredService<ITreeReading>()));
}
