using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Export;

namespace ThoughtTree.Client.App.Export;

public sealed class ExportParts : IAppPart
{
    public static SheetName Sheet { get; } = SheetName.Of("export");

    public static CommandName Open { get; } = CommandName.Of("export.open");

    public void Register(PartsRegistry parts) => parts
        .Hears(typeof(ChosenExportSlice), typeof(OpeningAnExport), typeof(ChoosingAFormat), typeof(ConfirmingTheWarning), typeof(ExplainingTheWarning))
        .Hears(typeof(ConfirmingAnExport), typeof(SavingAFile), typeof(KeepingARecord), typeof(RecordingAnExport))
        .Offers(new ExportAnItem())
        .Brings(EventInTheLog.Of<ItemExported>(CommandName.Of("item.export")))
        .Services
        .AddSingleton(services => new ExportDisplay(services.GetRequiredService<IState<ChosenExport>>(), services.GetRequiredService<ITreeReading>()));
}
