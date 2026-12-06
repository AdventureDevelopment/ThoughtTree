namespace ThoughtTree.Client.Specs.Support;

public static class Screenshots
{
    public static string Directory { get; } = Path.Combine(AppContext.BaseDirectory, "screenshots");

    public static string PathOf(string state, Look look) => Path.Combine(Directory, $"{state}-{look.Name}.png");
}
