namespace ThoughtTree.Architecture.Rules.Support;

internal static class Repository
{
    private static readonly string[] BuildOutputFolders = ["bin", "obj", "TestResults", "node_modules", "StrykerOutput"];

    public static string Root { get; } = FindRoot();

    public static string PathOf(params string[] parts) => Path.Combine([Root, .. parts]);

    public static string Relative(string path) => Path.GetRelativePath(Root, path).Replace('\\', '/');

    public static IReadOnlyList<string> Files(string directory, string searchPattern)
    {
        var start = PathOf(directory);
        if (!Directory.Exists(start))
        {
            return [];
        }

        return Directory.EnumerateFiles(start, searchPattern, SearchOption.AllDirectories)
            .Where(file => !IsBuildOutput(file))
            .Order(StringComparer.Ordinal)
            .ToList();
    }

    public static IEnumerable<string> ListedLines(params string[] parts) =>
        File.ReadAllLines(PathOf(parts)).Select(line => line.Trim()).Where(line => line.Length > 0 && !line.StartsWith('#'));

    private static bool IsBuildOutput(string path)
    {
        var parts = Relative(path).Split('/');
        return parts.Intersect(BuildOutputFolders).Any();
    }

    private static string FindRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "ThoughtTree.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName
            ?? throw new InvalidOperationException("ThoughtTree.slnx not found above " + AppContext.BaseDirectory);
    }
}
