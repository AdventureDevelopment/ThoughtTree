using Microsoft.JSInterop;

namespace ThoughtTree.Client.Trial.Adapters;

public sealed class PageScript
{
    private const string Path = "./_content/ThoughtTree.Client.Trial/trial.js";

    private readonly Task<IJSInProcessObjectReference> loaded;

    public PageScript(IJSRuntime runtime)
    {
        this.loaded = LoadAsync(runtime);
    }

    public async Task Tell(string function, object argument)
    {
        var script = await this.loaded.ConfigureAwait(true);
        try
        {
            script.InvokeVoid(function, argument);
        }
        catch (JSException failure)
        {
            throw Failed(function, failure);
        }
    }

    public async Task<TAnswer> Ask<TAnswer>(string function, params object[] arguments)
    {
        var script = await this.loaded.ConfigureAwait(true);
        try
        {
            return script.Invoke<TAnswer>(function, arguments);
        }
        catch (JSException failure)
        {
            throw Failed(function, failure);
        }
    }

    public async Task<TAnswer> AskAndWait<TAnswer>(string function, params object[] arguments)
    {
        var script = await this.loaded.ConfigureAwait(true);
        try
        {
            return await script.InvokeAsync<TAnswer>(function, arguments).ConfigureAwait(true);
        }
        catch (JSException failure)
        {
            throw Failed(function, failure);
        }
    }

    private static async Task<IJSInProcessObjectReference> LoadAsync(IJSRuntime runtime)
    {
        try
        {
            return await runtime.InvokeAsync<IJSInProcessObjectReference>("import", Path).ConfigureAwait(true);
        }
        catch (JSException failure)
        {
            throw Failed(Path, failure);
        }
    }

    private static InvalidOperationException Failed(string call, JSException failure) => new($"The page script failed at {call}.", failure);
}
