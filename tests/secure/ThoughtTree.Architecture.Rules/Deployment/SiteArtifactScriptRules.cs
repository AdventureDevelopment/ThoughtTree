using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Deployment;

/// <summary>
/// ADR-046: eng/deploy/site_artifact.py is the only check between a build artifact and a job that holds a
/// deployment identity (previews from pull requests; promotion of a deploy-test run to production). Its tests
/// (site_artifact_tests.py, Python standard library, recorded API answers and zip fixtures, no network) run here,
/// so the branch check fails when one of its checks is dropped.
/// </summary>
[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-046")]
public sealed class SiteArtifactScriptRules
{
    [Fact]
    public async Task The_artifact_checks_of_site_artifact_py_hold()
    {
        const int TestsOn20261119 = 48;
        await PythonTests.ShouldPass("tests/secure/ThoughtTree.Architecture.Rules/Deployment/site_artifact_tests.py", TestsOn20261119, "tests of site_artifact.py were removed").ConfigureAwait(true);
    }
}
