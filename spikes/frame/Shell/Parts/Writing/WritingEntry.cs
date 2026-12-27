using Contributions.App.General;
using Contributions.App.Parts.Writing;

namespace Contributions.Shell.Parts.Writing;

public sealed class WritingEntry : IEntry
{
    public string Name => "writing";

    public void Register(Registry registry) => registry
        .Hears(typeof(WritingFeature), typeof(WritingReducers), typeof(WritingEffects))
        .Brings<IWrittenItem, WrittenItem>()
        .Fills(PlaceNames.TitleField, typeof(TitleField));
}
