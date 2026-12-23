using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client;
using ThoughtTree.Client.Adapters;
using ThoughtTree.Client.App;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Import;
using ThoughtTree.Client.Outline;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
Program.AddServices(builder);
await builder.Build().RunAsync().ConfigureAwait(false);

public partial class Program
{
    public static void AddServices(WebAssemblyHostBuilder builder)
    {
        builder.RootComponents.Add<Root>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        builder.Services.AddLocalization();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<IIdGenerator, RandomIds>();
        builder.Services.AddSingleton(services => new TreeStart(
            TutorialTexts.Tree(services.GetRequiredService<IStringLocalizer<TutorialTexts>>()),
            OutlineTexts.InboxTitle(services.GetRequiredService<IStringLocalizer<OutlineTexts>>())));
        builder.Services.AddSingleton<OutlineScreen>();
        builder.Services.AddSingleton<BrowserPage>();
        builder.Services.AddSingleton<IBrowserPage>(services => services.GetRequiredService<BrowserPage>());
        builder.Services.AddSingleton<IBrowserHistory>(services => services.GetRequiredService<BrowserPage>());
        builder.Services.AddSingleton<IDragGestures, DragGestures>();
        builder.Services.AddSingleton<NoteEditor>();
        builder.Services.AddSingleton<INoteEditor>(services => services.GetRequiredService<NoteEditor>());
        builder.Services.AddSingleton<INoteEditorView>(services => services.GetRequiredService<NoteEditor>());
        builder.Services.AddSingleton<NoteFormatting>();
        builder.Services.AddSingleton<IPageVisibility, PageVisibilityEvents>();
        builder.Services.AddSingleton<PageKeyboard>();
        builder.Services.AddSingleton<IReadableFiles, ReadableFiles>();
        builder.Services.AddTransient<BranchFiles>();
        builder.Services.AddSingleton<IChosenFiles, ChosenFiles>();
        builder.Services.AddSingleton<ITextDecoding, TextDecoding>();
        builder.Services.AddSingleton<IShownPicture, ShownPicture>();
        builder.Services.AddSingleton<IStepMarks, StepMarks>();
        builder.Services.AddSingleton<IImportTexts, ReportWords>();
        builder.Services.AddTransient<FileImport>();
        builder.Services.AddTransient<KeyboardFocus>();
    }
}
