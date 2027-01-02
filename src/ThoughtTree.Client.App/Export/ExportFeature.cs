using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Export;

namespace ThoughtTree.Client.App.Export;

public static class ExportFeature
{
    public static void AddExport(this IFeatureStates states)
    {
        states.Keep(PastExports.Empty, static (past, domainEvent) => past.After(domainEvent));
        states.Keep(ChosenExport.None, static (chosen, appEvent) => chosen.After(appEvent));
    }
}
