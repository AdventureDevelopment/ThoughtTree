using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Deployment;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-046")]
public sealed class PreviewIndexScriptRules
{
    [Fact]
    public async Task The_index_shows_pull_request_text_only_escaped()
    {
        const int TestsOn20261207 = 38;
        await PythonTests.ShouldPass("tests/secure/ThoughtTree.Architecture.Rules/Deployment/preview_index_tests.py", TestsOn20261207, "tests of preview_index.py were removed").ConfigureAwait(true);
    }
}
