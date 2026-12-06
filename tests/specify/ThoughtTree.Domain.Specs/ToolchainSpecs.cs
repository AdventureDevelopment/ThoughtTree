using LambdaTale;

namespace ThoughtTree.Domain.Specs;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-075")]
public sealed class ToolchainSpecs
{
    [Scenario]
    public void Steps_of_a_scenario_run_in_the_order_written()
    {
        List<string> steps = default!;

        "Given a scenario that has run no step yet"
            .x(() => steps = []);

        "When its next step runs"
            .x(() => steps.Add("when"));

        "And one more step runs"
            .x(() => steps.Add("and"));

        "Then the steps ran in the order written"
            .x(() => steps.ShouldBe(["when", "and"]));
    }
}
