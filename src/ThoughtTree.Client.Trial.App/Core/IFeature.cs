namespace ThoughtTree.Client.Trial.App.Core;

public interface IFeature
{
    public FeatureName Name { get; }

    public IReadOnlyList<Type> States { get; }

    public IReadOnlyList<Type> Listeners { get; }

    public IReadOnlyList<Filling> Fillings { get; }
}
