using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Deployment;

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
