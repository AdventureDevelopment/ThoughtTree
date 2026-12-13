using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-054")]
public sealed class TestBuildRules
{
    private const string SourceFolder = "src";

    private const string TestFolder = "tests";

    private static readonly IReadOnlyList<string> TestProjects = ProjectFile.All(TestFolder).Select(project => project.Name).ToList();

    [Fact]
    public void No_source_project_references_a_test_project()
    {
        var offenders = ProjectFile.All(SourceFolder)
            .SelectMany(project => project.ProjectReferences.Intersect(TestProjects).Select(reference => $"{project.Name} -> {reference}"));

        offenders.ShouldBeEmpty("test builds and their hooks never reach the production build (docs/architecture.md section 8)");
    }

    [Fact]
    public void Build_output_of_the_source_projects_holds_no_test_assembly()
    {
        var outputs = ProjectFile.All(SourceFolder).Select(project => OutputFolderOf(project.Path)).Where(Directory.Exists).ToList();
        var offenders = outputs
            .SelectMany(folder => Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
            .Where(file => TestProjects.Any(test => Path.GetFileName(file).StartsWith(test + ".", StringComparison.Ordinal)))
            .Select(Repository.Relative);

        outputs.ShouldNotBeEmpty("the architecture rules build the source projects first");
        offenders.ShouldBeEmpty("test builds and their hooks never reach the production build (docs/architecture.md section 8)");
    }

    private static string OutputFolderOf(string projectFile)
    {
        var ownOutput = new DirectoryInfo(AppContext.BaseDirectory);
        var configuration = ownOutput.Parent!.Name;
        return Path.Combine(Path.GetDirectoryName(projectFile)!, "bin", configuration, ownOutput.Name);
    }
}
