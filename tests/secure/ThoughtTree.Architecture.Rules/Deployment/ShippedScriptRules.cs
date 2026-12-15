using System.Text.RegularExpressions;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Deployment;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-045")]
[Trait("ADR", "ADR-052")]
public sealed partial class ShippedScriptRules
{
    private static IReadOnlyList<string> ShippedScripts => Repository.Files(Path.Combine("src", "ThoughtTree.Client", "wwwroot"), "*.js");

    [Fact]
    public void No_shipped_script_injects_styles_or_evaluates_strings()
    {
        ShippedScripts.ShouldNotBeEmpty();
        var offenders = ShippedScripts
            .SelectMany(script => StyleOrCodeInjection().Matches(File.ReadAllText(script)).Select(match => $"{Repository.Relative(script)}: {match.Value}"))
            .Distinct()
            .ToList();

        offenders.ShouldBeEmpty("styles come only from the static sheets the page links (ADR-045), markup never from strings (ADR-052)");
    }

    [Theory]
    [InlineData("const sheet = new CSSStyleSheet();")]
    [InlineData("sheet.insertRule(rule, 0)")]
    [InlineData("root.adoptedStyleSheets = [sheet]")]
    [InlineData("document.createElement(\"style\")")]
    [InlineData("document.createElement('style')")]
    [InlineData("sheet.replaceSync(text)")]
    [InlineData("element.setAttribute(\"style\", text)")]
    [InlineData("element.innerHTML = text")]
    [InlineData("eval(text)")]
    [InlineData("new Function(text)")]
    public void A_style_or_code_injection_is_found(string code)
    {
        StyleOrCodeInjection().IsMatch(code).ShouldBeTrue();
    }

    [GeneratedRegex(@"CSSStyleSheet|insertRule|adoptedStyleSheets|replaceSync|createElement\(\s*[""']style[""']\s*\)|setAttribute\(\s*[""']style[""']|innerHTML|outerHTML|insertAdjacentHTML|\beval\(|new Function\b", RegexOptions.CultureInvariant)]
    private static partial Regex StyleOrCodeInjection();
}
