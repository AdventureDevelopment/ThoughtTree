namespace ThoughtTree.Architecture.Rules.Support;

/// <summary>Locates the repository from the test output folder and lists its files without build output.</summary>
internal static class Repository
{
    public static string Root { get; } = FindRoot();

    public static string PathOf(params string[] parts) => Path.Combine([Root, .. parts]);

    public static string Relative(string path) => Path.GetRelativePath(Root, path).Replace('\\', '/');

    /// <summary>Files below <paramref name="directory"/> matching the pattern, without bin/, obj/, TestResults/ and node_modules/ folders.</summary>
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

    /// <summary>The lines of a list file below the root, trimmed, without blank lines and lines starting with <c>#</c>.</summary>
    public static IEnumerable<string> ListedLines(params string[] parts) =>
        File.ReadAllLines(PathOf(parts)).Select(line => line.Trim()).Where(line => line.Length > 0 && !line.StartsWith('#'));

    private static bool IsBuildOutput(string path)
    {
        var parts = Relative(path).Split('/');
        return parts.Contains("bin") || parts.Contains("obj") || parts.Contains("TestResults") || parts.Contains("node_modules");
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
