namespace ThoughtTree.Client.Trial.App.Core;

public sealed class Fillings(IEnumerable<IFeature> features)
{
    private readonly ILookup<PlaceName, Type> componentsByPlace =
        features.SelectMany(feature => feature.Fillings).ToLookup(filling => filling.Place, filling => filling.Component);

    public IEnumerable<Type> Of(PlaceName place) => this.componentsByPlace[place];
}
