using Contributions.App.General;
using Contributions.App.Parts.Interaction;

namespace Contributions.Shell.Parts.Interaction;

public sealed class InteractionEntry : IEntry
{
    public string Name => "interaction";

    public void Register(Registry registry) => registry
        .Hears(typeof(InteractionFeature), typeof(InteractionReducers), typeof(SelectingReducers), typeof(WritingEffects), typeof(SelectionLooks))
        .Brings<IPresence, InteractionPresence>()
        .Offers<SelectOffer>()
        .Decorates<SelectionCircle>()
        .Fills(PlaceNames.TitleField, typeof(TitleField));
}
