using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-097")]
public sealed class MeasureScriptRules
{
    [Fact]
    public async Task The_measures_of_measure_types_py_hold()
    {
        const int TestsOn20261210 = 16;
        await PythonTests.ShouldPass("tests/secure/ThoughtTree.Architecture.Rules/Harness/measure_types_tests.py", TestsOn20261210, "tests of measure_types.py were removed").ConfigureAwait(true);
    }
}
