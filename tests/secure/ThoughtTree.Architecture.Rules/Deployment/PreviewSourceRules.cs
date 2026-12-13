using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Deployment;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-047")]
public sealed class PreviewSourceRules
{
    private const string SourceStep = "source";
    private const string SourceOutput = "steps.source.outputs.source";

    [Fact]
    public async Task The_choice_of_what_a_preview_publishes_holds()
    {
        await PythonTests.ShouldPass("tests/secure/ThoughtTree.Architecture.Rules/Deployment/preview_source_tests.py", 6, "tests of preview_source.py were removed").ConfigureAwait(true);
    }

    [Fact]
    public void The_preview_build_chooses_its_source_from_the_list_of_paths_that_never_reach_a_preview()
    {
        var steps = PreviewBuildSteps();
        var choice = steps.Single(step => Workflow.Scalar(Workflow.Child(step.Node, "id")) == SourceStep);

        choice.Run.ShouldNotBeNull();
        choice.Run.ShouldContain("eng/deploy/preview_source.py choose --skip-paths eng/preview-skip-paths.txt");
        File.Exists(Repository.PathOf("eng", "preview-skip-paths.txt")).ShouldBeTrue();
    }

    [Fact]
    public void Every_step_after_the_choice_runs_only_for_a_chosen_source()
    {
        var steps = PreviewBuildSteps();
        var after = steps.SkipWhile(step => Workflow.Scalar(Workflow.Child(step.Node, "id")) != SourceStep).Skip(1).ToList();

        after.ShouldNotBeEmpty();
        after.Where(step => Workflow.Scalar(Workflow.Child(step.Node, "if"))?.Contains(SourceOutput, StringComparison.Ordinal) != true)
            .Select(step => Workflow.Scalar(Workflow.Child(step.Node, "name")))
            .ShouldBeEmpty("a pull request that changes only paths of eng/preview-skip-paths.txt builds and uploads nothing, so preview-deploy.yml deploys nothing");
    }

    private static IReadOnlyList<WorkflowStep> PreviewBuildSteps() =>
        Workflow.Load(Repository.PathOf(".github", "workflows", "preview-build.yml")).Jobs.Single().Steps;
}
