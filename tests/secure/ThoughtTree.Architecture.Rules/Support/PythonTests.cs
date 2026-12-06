using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThoughtTree.Architecture.Rules.Support;

/// <summary>Runs a Python unittest file of the repository isolated and checks that it passed with at least a given number of tests.</summary>
internal static partial class PythonTests
{
    public static async Task ShouldPass(string relativePath, int minimumTests, string removedMessage)
    {
        var start = new ProcessStartInfo("python3")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = Repository.Root,
        };
        foreach (var argument in new[] { "-I", Repository.PathOf(relativePath.Split('/')), Repository.Root })
        {
            start.ArgumentList.Add(argument);
        }

        using var process = Process.Start(start) ?? throw new InvalidOperationException("python3 did not start");
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync().ConfigureAwait(true);
        var log = await error.ConfigureAwait(true) + await output.ConfigureAwait(true);

        process.ExitCode.ShouldBe(0, log);
        log.ShouldContain("\nOK");
        var ran = TestsRan().Match(log);
        ran.Success.ShouldBeTrue(log);
        int.Parse(ran.Groups[1].Value, CultureInfo.InvariantCulture).ShouldBeGreaterThanOrEqualTo(minimumTests, removedMessage);
    }

    [GeneratedRegex(@"Ran (\d+) tests?", RegexOptions.CultureInvariant)]
    private static partial Regex TestsRan();
}
