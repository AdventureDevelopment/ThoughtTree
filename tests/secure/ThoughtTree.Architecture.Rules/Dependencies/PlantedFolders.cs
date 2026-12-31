namespace ThoughtTree.Architecture.Rules.Dependencies.PlantedFolders.Weather
{
    internal sealed record Rain;
}

namespace ThoughtTree.Architecture.Rules.Dependencies.PlantedFolders.Harvest
{
    internal sealed record Crop;

    internal sealed record Basket;
}

namespace ThoughtTree.Architecture.Rules.Dependencies.PlantedFolders.Soil
{
    using ThoughtTree.Architecture.Rules.Dependencies.PlantedFolders.Harvest;
    using ThoughtTree.Architecture.Rules.Dependencies.PlantedFolders.Weather;

    internal sealed record Seed(Rain Rain);

    internal sealed record FormerUser(Seed Seed);

    internal sealed record ListedUser(Basket Basket, Crop Crop);

    internal sealed class FieldUser
    {
        private readonly Crop crop = new();

        public override string ToString() => this.crop.ToString();
    }

    internal static class PatternUser
    {
        public static string NameOf(object found) => found switch
        {
            Crop => "crop",
            _ => "other",
        };
    }

    internal static class LambdaUser
    {
        public static IEnumerable<string> NamesOf(IEnumerable<Seed> seeds) => seeds.Select(seed => $"{seed}{new Crop()}");
    }

    internal sealed record ListUser(IReadOnlyList<Crop> Crops);

    internal static class OuterUser
    {
        internal sealed record Nested(Crop Crop);
    }
}

namespace ThoughtTree.Architecture.Rules.Dependencies.PlantedFolders.Soil.Deep
{
    using ThoughtTree.Architecture.Rules.Dependencies.PlantedFolders.Harvest;

    internal sealed record DeepUser(Crop Crop);
}
