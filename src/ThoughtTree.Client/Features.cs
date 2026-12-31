using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Framework.Contracts;

namespace ThoughtTree.Client;

public static class Features
{
    public static void AddTo(IFeatureStates states)
    {
        states.AddExport();
    }
}
