using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed class FeatureChangeRules
{
    [Fact]
    public async Task The_tests_of_feature_changes_py_hold()
    {
        const int TestsOn20261228 = 68;
        await PythonTests.ShouldPass("tests/secure/ThoughtTree.Architecture.Rules/Harness/feature_changes_tests.py", TestsOn20261228, "tests of feature_changes.py were removed").ConfigureAwait(true);
    }

    [Fact]
    public void Every_folder_is_shared_old_or_a_listed_feature()
    {
        var named = Repository.ListedLines("eng/feature-changes/folders.txt").Select(line => line.Split(' ')[1]).ToHashSet(StringComparer.Ordinal);
        var listed = ThoughtTree.Client.Features.All.Select(part => part.GetType().Namespace!.Split('.')[^1]).ToHashSet(StringComparer.Ordinal);

        UnknownFolders(FeatureFoldersIn(Repository.Root), named, listed).ShouldBeEmpty("a folder is a feature with a line in the feature list, or eng/feature-changes/folders.txt names it");
    }

    [Fact]
    public void A_folder_in_neither_list_is_found() => UnknownFolders(["Attic", "Garden", "General"], ["General"], ["Garden"]).ShouldBe(["Attic"]);

    [Fact]
    public void Folders_of_the_app_and_of_the_tests_are_found()
    {
        var root = Directory.CreateTempSubdirectory();
        foreach (var folder in new[] { "src/App/Garden/Beds", "src/App/bin/Debug", "tests/specify/App.Specs/Pond", "tests/data/formats/one" })
        {
            root.CreateSubdirectory(folder);
        }

        FeatureFoldersIn(root.FullName).ShouldBe(["Garden", "Pond"], ignoreOrder: true);
        root.Delete(recursive: true);
    }

    private static IEnumerable<string> UnknownFolders(IEnumerable<string> folders, HashSet<string> named, HashSet<string> listed) =>
        folders.Where(folder => !named.Contains(folder) && !listed.Contains(folder));

    private static List<string> FeatureFoldersIn(string root)
    {
        var testProjects = Subfolders(Path.Combine(root, "tests")).Where(intent => Path.GetFileName(intent) != "data").SelectMany(Subfolders);
        return Subfolders(Path.Combine(root, "src")).Concat(testProjects).SelectMany(Subfolders).Select(folder => Path.GetFileName(folder)).Distinct(StringComparer.Ordinal).ToList();
    }

    private static IEnumerable<string> Subfolders(string folder) => Directory.EnumerateDirectories(folder).Where(name => Path.GetFileName(name) is not ("bin" or "obj"));
}
