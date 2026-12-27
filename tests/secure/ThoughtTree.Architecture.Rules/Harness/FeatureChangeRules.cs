using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed class FeatureChangeRules
{
    [Fact]
    public async Task The_check_of_a_feature_change_finds_its_planted_breaches()
    {
        const int TestsOn20261227 = 19;
        await PythonTests.ShouldPass("tests/secure/ThoughtTree.Architecture.Rules/Harness/feature_check_tests.py", TestsOn20261227, "tests of feature_check.py were removed").ConfigureAwait(true);
    }
}
