using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Deployment;

/// <summary>
/// ADR-046: eng/deploy/preview_index.py runs with the preview identity and shows pull request headings and
/// descriptions, untrusted text, on the preview site's main address. Its tests (preview_index_tests.py, recorded
/// answers, no network) pin the escaping, the length limits, links only from the workflow itself, and a policy
/// without script.
/// </summary>
[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-046")]
public sealed class PreviewIndexScriptRules
{
    [Fact]
    public async Task The_index_shows_pull_request_text_only_escaped()
    {
        const int TestsOn20261206 = 23;
        await PythonTests.ShouldPass("tests/secure/ThoughtTree.Architecture.Rules/Deployment/preview_index_tests.py", TestsOn20261206, "tests of preview_index.py were removed").ConfigureAwait(true);
    }
}
