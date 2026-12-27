using Contributions.App.General;
using Contributions.App.Parts.Interaction;

namespace Contributions.Shell.Parts.Interaction;

public sealed class InteractionEntry : IEntry
{
    public string Name => "interaction";

    public void Register(Registry registry) => registry
        .Hears(typeof(InteractionFeature), typeof(InteractionReducers), typeof(WritingEffects))
        .Brings<IPresence, InteractionPresence>()
        .Brings<ISelectedItem, SelectedItem>()
        .Fills(PlaceNames.TitleField, typeof(TitleField));
}
