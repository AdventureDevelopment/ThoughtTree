using System.Buffers;
using System.Globalization;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using System.Text.Json.Nodes;
using Spike2App;
using SpikeCore;

namespace Spike3App;

/// <summary>
/// Runs one scenario of spike 3 per page load (docs/plan/next-work.md, "Spike 3: signed events") and reports a JSON
/// result. Scenarios: setup | capability | replay1 | replay3 | replay3-ed25519 | replay3-p256 | replay3-unchecked | sync.
/// </summary>
[System.Runtime.Versioning.SupportedOSPlatform("browser")]
public sealed class Runner
{
    // Spike 1's reference dataset of 100,000 events (docs/spikes/spike-1/data/manifest.json); test data only.
    private const string SeedLabel = "thoughttree-spike-1-reference-v1";
    private const string KeyId = "k812292d";
    private const string AccountId = "080b131c-0007-4000-8000-000000000001";
    private const string TreeId = "080b131c-0008-4000-8000-000000000001";
    private const string ExpectedChecksum = "effc144400289563f807cb9d3afcbeba574fca375a4a4eb7a4cd0063c0f57a37";
    private const int Events = 100_000, BlockSize = 1000, ChunkBlocks = 10;
    private const string SetupVersion = "spike3-setup-1";

    private static readonly HashSet<string> TextTypes = new(StringComparer.Ordinal)
        { "item.created", "item.title-changed", "item.note-changed", "relation.note-changed", "relation-type.set", "device.joined" };

    /// <summary>Replay scenarios: the stores read, and the algorithm whose signatures are checked (null: none).</summary>
    private static readonly Dictionary<string, (string Stores, string? Algorithm, bool Check)> Replays = new()
    {
        ["replay1"] = ("L1", null, false),
        ["replay3"] = ("L3e,L3c", null, false),
        ["replay3-ed25519"] = ("Ee,Ec", "ed25519", true),
        ["replay3-p256"] = ("Pe,Pc", "p256", true),
        ["replay3-unchecked"] = ("Ee,Ec", "ed25519", false),
    };

    public ContentProjection? Projection;
    public string Status = "starting";
    public int Progress;
    public readonly JsonObject Result = new();
    private readonly JsonObject phases = new();
    private Func<Task> render = () => Task.CompletedTask;

    public static string BuildMode =>
        typeof(Runner).Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyMetadataAttribute), false)
            .Cast<System.Reflection.AssemblyMetadataAttribute>().FirstOrDefault(attribute => attribute.Key == "SpikeBuild")?.Value ?? "unknown";

    private void Phase(string name, double ms) => this.phases[name] = Math.Round((this.phases[name]?.GetValue<double>() ?? 0) + ms, 3);
    private static double Round(double value) => Math.Round(value, 3);

    public async Task RunAsync(Func<Task> renderPage)
    {
        this.render = renderPage;
        var scenario = Js.Query("scenario");
        if (scenario.Length == 0) scenario = "replay1";
        this.Result["scenario"] = scenario;
        this.Result["build"] = BuildMode;
        await Js.InitKey(SeedLabel, KeyId, AccountId, TreeId);
        await Js.Open();
        if (scenario == "setup") { await this.Setup(); return; }
        if (await Js.GetMeta("setup") != "\"" + SetupVersion + "\"") throw new InvalidOperationException("test data missing: run scenario=setup first");

        if (Replays.TryGetValue(scenario, out var replay)) { await this.ReplayCase(replay.Stores, replay.Algorithm, replay.Check); return; }
        switch (scenario)
        {
            case "capability": this.Result["capability"] = JsonNode.Parse(await Js.Capability()); this.Status = "capability checked"; break;
            case "sync": await this.Sync(); break;
            default: throw new InvalidOperationException("unknown scenario " + scenario);
        }
    }

    // ---- Setup: generate the dataset, the device keys, and write every layout ----

    private async Task Setup()
    {
        await Js.ResetAll();
        await Js.Open();
        this.Status = "generating 100,000 events";
        await this.render();
        var started = Js.Now();
        var seed = SplitMix64.SeedFromLabel(SeedLabel);
        var builder = new DatasetGenerator.EventLogBuilder(new SplitMix64(seed), (uint)(seed >> 32));
        builder.Build(Events);
        this.Phase("generateMs", Js.Now() - started);
        this.Result["generatorChecksumOk"] = builder.Shadow.Checksum() == ExpectedChecksum;
        var deviceIndex = builder.DeviceIds.Select((id, index) => (id, index)).ToDictionary(pair => pair.id, pair => pair.index, StringComparer.Ordinal);
        this.Result["support"] = JsonNode.Parse(await Js.SetupKeys(builder.DeviceIds.Length));

        var events = builder.Events;
        int blobs = 0;
        for (int block = 0; block * BlockSize < events.Count; block++)
        {
            started = Js.Now();
            var spike1Lines = new ArrayBufferWriter<byte>();
            var eventLines = new ArrayBufferWriter<byte>();
            var contentLines = new ArrayBufferWriter<byte>();
            var eventLengths = new List<int>(); var contentLengths = new List<int>();
            var eventDevices = new List<int>(); var contentDevices = new List<int>();
            int first = block * BlockSize, last = Math.Min(events.Count, (block + 1) * BlockSize);
            for (int index = first; index < last; index++)
            {
                var (eventId, record) = events[index];
                var (structure, content) = ContentFormat.Split(record);
                var device = deviceIndex[record.DeviceId];
                Write(spike1Lines, ContentFormat.Line(new BlockLine { Id = eventId, Event = record }, Spike2Json.Relaxed.BlockLine));
                eventLengths.Add(Write(eventLines, ContentFormat.Line(new BlockLine { Id = eventId, Event = structure }, Spike2Json.Relaxed.BlockLine)));
                eventDevices.Add(device);
                if (content == null) continue;
                content.Id = ContentFormat.BlobIdOf(eventId);
                contentLengths.Add(Write(contentLines, ContentFormat.Line(content, Spike2Json.Relaxed.Content)));
                contentDevices.Add(device);
            }
            blobs += contentLengths.Count;
            Js.Stage("l1", spike1Lines);
            Js.Stage("e", eventLines);
            Js.Stage("c", contentLines);
            this.Phase("setupSerializeMs", Js.Now() - started);
            await Js.SetupBlock(block, first + 1, last, Csv(eventLengths), Csv(contentLengths), Csv(eventDevices), Csv(contentDevices));
            this.Progress = last;
            this.Status = $"stored {this.Progress} of {events.Count} events in every layout";
            await this.render();
        }
        await Js.PutMeta("setup", "\"" + SetupVersion + "\"");
        this.Result["events"] = events.Count;
        this.Result["blobs"] = blobs;
        this.Result["devices"] = builder.DeviceIds.Length;
        this.Result["sizes"] = JsonNode.Parse(Js.SetupSizes());
        this.Status = "setup done";
        this.Progress = 0;
    }

    private static int Write(ArrayBufferWriter<byte> writer, byte[] bytes) { writer.Write(bytes); return bytes.Length; }
    private static string Csv(IEnumerable<int> values) => string.Join(',', values.Select(value => value.ToString(CultureInfo.InvariantCulture)));

    // ---- Case (2): replay from blocks, with or without a signature check per event and per content blob ----

    private async Task ReplayCase(string stores, string? algorithm, bool check)
    {
        if (algorithm != null)
        {
            var support = JsonNode.Parse(await Js.SupportJson())!;
            if (support[algorithm]?["supported"]?.GetValue<bool>() != true)
            {
                this.Result["unsupported"] = algorithm;
                this.Status = algorithm + " not supported here";
                return;
            }
        }
        this.Projection = new ContentProjection();
        var start = Js.Now();
        await this.ReplayBlocks(stores, check, this.Projection);
        this.Status = "tree visible";
        await this.render();
        Js.Mark("tree-visible");
        this.Result["replayMs"] = Round(Js.Now() - start);
        this.Result["items"] = this.Projection.Items.Count;
        this.Result["eventsApplied"] = this.Projection.EventsApplied;
        this.Result["memoryAfterTree"] = JsonNode.Parse(Js.Memory());
        this.Result["checksumOk"] = this.Projection.Checksum() == ExpectedChecksum;
    }

    /// <summary>Reads blocks in chunks of 10,000 events, parses each line and applies it; with a content store, joins each event with its blob.</summary>
    private async Task ReplayBlocks(string stores, bool check, ContentProjection projection)
    {
        bool joined = stores.Contains(',');
        int seq = 0;
        var lines = new List<BlockLine>(ChunkBlocks * BlockSize);
        var contents = new Dictionary<string, Content>(ChunkBlocks * BlockSize, StringComparer.Ordinal);
        for (int from = 0; ; from += ChunkBlocks)
        {
            int blocks = await Js.ReadBlocks(stores, from, ChunkBlocks, check);
            if (blocks == 0) break;
            var started = Js.Now();
            var eventBuffer = Js.TakeBuffer(0);
            var contentBuffer = joined ? Js.TakeBuffer(1) : null;
            this.Phase("copyMs", Js.Now() - started);
            started = Js.Now();
            lines.Clear();
            ForEachLine(eventBuffer, span => lines.Add(JsonSerializer.Deserialize(span, Spike2Json.Default.BlockLine)!));
            contents.Clear();
            if (contentBuffer != null)
            {
                ForEachLine(contentBuffer, span => { var content = JsonSerializer.Deserialize(span, Spike2Json.Default.Content)!; contents[content.Id!] = content; });
            }
            this.Phase("parseMs", Js.Now() - started);
            started = Js.Now();
            foreach (var line in lines)
            {
                var content = line.Content;
                if (joined && TextTypes.Contains(line.Event.Type)) contents.TryGetValue(ContentFormat.BlobIdOf(line.Id), out content);
                projection.Apply(line.Id, ++seq, line.Event, content);
            }
            this.Phase(joined ? "joinApplyMs" : "applyMs", Js.Now() - started);
            this.Progress = seq;
            this.Status = $"replayed {seq} events";
            await this.render();
        }
    }

    private static void ForEachLine(byte[] buffer, SpanAction action)
    {
        int start = 0;
        for (int index = 0; index < buffer.Length; index++)
        {
            if (buffer[index] != (byte)'\n') continue;
            if (index > start) action(buffer.AsSpan(start, index - start));
            start = index + 1;
        }
    }
    private delegate void SpanAction(ReadOnlySpan<byte> span);

    // ---- Case (3): signing a sync batch of 1,000 events ----

    private async Task Sync()
    {
        // Not timed: the batch is the last 1,000 events of the dataset, read back from layout 3's last blocks.
        await Js.ReadBlocks("L3e,L3c", Events / BlockSize - 1, 1, false);
        var batch = new List<BlockLine>();
        ForEachLine(Js.TakeBuffer(0), span => batch.Add(JsonSerializer.Deserialize(span, Spike2Json.Default.BlockLine)!));
        var contents = new Dictionary<string, Content>(StringComparer.Ordinal);
        ForEachLine(Js.TakeBuffer(1), span => { var content = JsonSerializer.Deserialize(span, Spike2Json.Default.Content)!; contents[content.Id!] = content; });

        var support = JsonNode.Parse(await Js.SupportJson())!;
        var variants = new[] { "none", "ed25519", "p256" }.Where(variant => variant == "none" || support[variant]?["supported"]?.GetValue<bool>() == true).ToArray();
        int rounds = int.TryParse(Js.Query("rounds"), out var asked) ? asked : 5;
        var samples = variants.ToDictionary(variant => variant, _ => new List<JsonObject>());
        for (int round = 0; round < rounds; round++)
        {
            for (int offset = 0; offset < variants.Length; offset++)
            {
                var variant = variants[(offset + round) % variants.Length];
                var prefix = (0xf0000000u + (uint)round).ToString("x8", CultureInfo.InvariantCulture);
                this.Status = $"sync batch {variant}, round {round + 1} of {rounds}";
                await this.render();
                var started = Js.Now();
                var payloads = new ArrayBufferWriter<byte>(); var blobs = new ArrayBufferWriter<byte>();
                var eventLines = new ArrayBufferWriter<byte>(); var contentLines = new ArrayBufferWriter<byte>();
                var ids = new List<string>(); var blobIds = new List<string>();
                var payloadLengths = new List<int>(); var blobLengths = new List<int>(); var eventLineLengths = new List<int>(); var contentLineLengths = new List<int>();
                foreach (var line in batch)
                {
                    var eventId = prefix + line.Id[8..];
                    ids.Add(eventId);
                    payloadLengths.Add(Write(payloads, JsonSerializer.SerializeToUtf8Bytes(new PayloadWrapper { Event = line.Event }, Spike2Json.Relaxed.PayloadWrapper)));
                    eventLineLengths.Add(Write(eventLines, ContentFormat.Line(new BlockLine { Id = eventId, Event = line.Event }, Spike2Json.Relaxed.BlockLine)));
                    if (!contents.TryGetValue(ContentFormat.BlobIdOf(line.Id), out var content)) continue;
                    var blobId = ContentFormat.BlobIdOf(eventId);
                    blobIds.Add(blobId);
                    var payload = new Content { Title = content.Title, Note = content.Note, ReverseName = content.ReverseName, DeviceLabel = content.DeviceLabel, UserName = content.UserName };
                    blobLengths.Add(Write(blobs, JsonSerializer.SerializeToUtf8Bytes(payload, Spike2Json.Relaxed.Content)));
                    payload.Id = blobId;
                    contentLineLengths.Add(Write(contentLines, ContentFormat.Line(payload, Spike2Json.Relaxed.Content)));
                }
                Js.Stage("events", payloads);
                Js.Stage("blobs", blobs);
                Js.Stage("e", eventLines);
                Js.Stage("c", contentLines);
                var serializeMs = Js.Now() - started;
                var result = JsonNode.Parse(await Js.SyncWrite(variant, Events + 1, string.Join('\n', ids), string.Join('\n', blobIds),
                    Csv(payloadLengths), Csv(blobLengths), Csv(eventLineLengths), Csv(contentLineLengths)))!.AsObject();
                result["serializeMs"] = Round(serializeMs);
                result["savedMs"] = Round(serializeMs + result["signMs"]!.GetValue<double>() + result["encryptMs"]!.GetValue<double>() + result["storeMs"]!.GetValue<double>());
                samples[variant].Add(result);
            }
        }
        var outcome = new JsonObject();
        foreach (var variant in variants)
        {
            var list = samples[variant];
            var summary = new JsonObject();
            foreach (var key in new[] { "events", "blobs", "wireBytes", "paddedBytes", "crossedBucket" }) summary[key] = list[0][key]!.DeepClone();
            if (list[0]["receiveVerified"] != null) summary["receiveVerified"] = list.All(sample => sample["receiveVerified"]!.GetValue<bool>());
            foreach (var key in new[] { "serializeMs", "signMs", "encryptMs", "storeMs", "blockMs", "savedMs", "receiveVerifyMs" })
            {
                if (list[0][key] == null) continue;
                var values = list.Select(sample => sample[key]!.GetValue<double>()).Order().ToList();
                summary[key] = Round(values.Count % 2 == 1 ? values[values.Count / 2] : (values[values.Count / 2 - 1] + values[values.Count / 2]) / 2);
            }
            outcome[variant] = summary;
        }
        this.Result["sync"] = outcome;
        this.Result["syncRounds"] = rounds;
        this.Status = "sync measured";
    }

    public async Task<string> FinishAsync(double appReady, string? error)
    {
        this.Result["appReadyMs"] = Round(appReady);
        if (error != null) this.Result["error"] = error;
        this.Result["phases"] = this.phases;
        this.Result["jsPhases"] = JsonNode.Parse(Js.Stats());
        try { this.Result["storage"] = JsonNode.Parse(await Js.StorageEstimate()); } catch (JSException) { }
        this.Result["environment"] = JsonNode.Parse(Js.Environment());
        this.Result["dotnetVersion"] = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription;
        var json = this.Result.ToJsonString();
        Js.Report(json);
        return json;
    }
}
