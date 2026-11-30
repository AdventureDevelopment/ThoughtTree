using System.Runtime.InteropServices.JavaScript;

namespace Spike3App;

/// <summary>The only place that reaches the browser (spike stand-in for the adapter namespace, ADR-042).</summary>
[System.Runtime.Versioning.SupportedOSPlatform("browser")]
internal static partial class Js
{
    public const string Module = "spike3";

    public static Task Load(string baseUri) => JSHost.ImportAsync(Module, baseUri + "spike/interop.js");

    [JSImport("now", Module)] public static partial double Now();
    [JSImport("mark", Module)] public static partial void Mark(string name);
    [JSImport("stats", Module)] public static partial string Stats();
    [JSImport("query", Module)] public static partial string Query(string name);
    [JSImport("initKey", Module)] public static partial Task InitKey(string seedLabel, string keyId, string accountId, string treeId);
    [JSImport("open", Module)] public static partial Task Open();
    [JSImport("resetAll", Module)] public static partial Task ResetAll();
    [JSImport("getMeta", Module)] public static partial Task<string> GetMeta(string key);
    [JSImport("putMeta", Module)] public static partial Task PutMeta(string key, string json);
    [JSImport("setupKeys", Module)] public static partial Task<string> SetupKeys(int deviceCount);
    [JSImport("supportJson", Module)] public static partial Task<string> SupportJson();
    [JSImport("stage", Module)] public static partial void Stage(string slot, [JSMarshalAs<JSType.MemoryView>] Span<byte> bytes);
    [JSImport("bufferLength", Module)] public static partial int BufferLength(int index);
    [JSImport("takeBuffer", Module)] public static partial void TakeBuffer(int index, [JSMarshalAs<JSType.MemoryView>] Span<byte> into);
    [JSImport("setupBlock", Module)] public static partial Task SetupBlock(int block, int firstSeq, int lastSeq, string eventLens, string contentLens, string eventDevices, string contentDevices);
    [JSImport("setupSizes", Module)] public static partial string SetupSizes();
    [JSImport("readBlocks", Module)] public static partial Task<int> ReadBlocks(string stores, int from, int count, bool check);
    [JSImport("capability", Module)] public static partial Task<string> Capability();
    [JSImport("syncWrite", Module)] public static partial Task<string> SyncWrite(string variant, int firstSeq, string eventIds, string blobIds, string eventLens, string blobLens, string eventLineLens, string contentLineLens);
    [JSImport("storageEstimate", Module)] public static partial Task<string> StorageEstimate();
    [JSImport("environment", Module)] public static partial string Environment();
    [JSImport("memory", Module)] public static partial string Memory();
    [JSImport("report", Module)] public static partial void Report(string json);
    [JSImport("deviceHandOff", Module)] public static partial Task DeviceHandOff(string json);
    [JSImport("download", Module)] public static partial void Download(string json, string name);

    public static void Stage(string slot, System.Buffers.ArrayBufferWriter<byte> writer) =>
        Stage(slot, System.Runtime.InteropServices.MemoryMarshal.AsMemory(writer.WrittenMemory).Span);

    public static byte[] TakeBuffer(int index)
    {
        var buffer = new byte[BufferLength(index)];
        TakeBuffer(index, buffer);
        return buffer;
    }
}
