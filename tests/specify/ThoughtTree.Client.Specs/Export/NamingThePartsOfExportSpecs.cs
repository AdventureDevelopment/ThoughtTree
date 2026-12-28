using LambdaTale;
using ThoughtTree.Client.Adapters;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class NamingThePartsOfExportSpecs
{
    [Scenario]
    [InlineData("open-export")]
    [InlineData("export-sheet")]
    public void D_205_The_log_names_the_parts_of_the_export(string reported)
    {
        var word = LogWord.Empty;

        "When the page reports a part of the export"
            .x(() => word = PartWords.Of(reported));

        "Then the log has its test id"
            .x(() => word.Text.ShouldBe(reported));
    }
}
