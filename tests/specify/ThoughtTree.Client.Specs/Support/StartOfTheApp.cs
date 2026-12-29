using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Parts.Sheets;
using ThoughtTree.Client.General;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed record StartOfTheApp(IReadOnlyList<string> Problems, IReadOnlyList<string> Offered)
{
    public static async Task<StartOfTheApp> WithAsync(IReadOnlyList<IAppPart> parts)
    {
        await using var app = new ComposedApp(parts);
        var missing = app.Missing();
        if (missing.Count > 0)
        {
            return new(missing, []);
        }

        await app.StartAsync();
        var commands = app.Services.GetRequiredService<IItemCommands>().Names;
        var problems = new List<string>();
        foreach (var command in OfferedOnTheFirstItem(app))
        {
            problems.AddRange(await ProblemsWithTheSheetOfAsync(app, command));
        }

        return new(problems, [.. commands.Select(command => command.Text)]);
    }

    private static async Task<IReadOnlyList<string>> ProblemsWithTheSheetOfAsync(ComposedApp app, CommandName command)
    {
        var screen = app.Services.GetRequiredService<OutlineScreen>();
        screen.SelectFirst();
        OfferedInTheItemMenu.Choose(screen, command);
        var sheets = app.Services.GetRequiredService<SheetsDisplay>().FromBottomToTop.ToList();
        var drawn = app.Services.GetServices<Filling>().Select(filling => filling.Place).ToHashSet();
        var error = await Record.ExceptionAsync(() => app.DrawAsync<Place>(new() { [nameof(Place.Name)] = PlaceName.OverThePage }));
        sheets.ForEach(sheet => app.Give(new CloseSheet(sheet)));
        return
        [
            .. sheets.Where(sheet => !drawn.Contains(PlaceName.InTheSheet(sheet))).Select(sheet => $"nothing draws the sheet '{sheet}'"),
            .. error is null ? Array.Empty<string>() : [error.Message],
        ];
    }

    private static IReadOnlyList<CommandName> OfferedOnTheFirstItem(ComposedApp app)
    {
        var screen = app.Services.GetRequiredService<OutlineScreen>();
        screen.SelectFirst();
        return OfferedInTheItemMenu.On(screen);
    }
}
