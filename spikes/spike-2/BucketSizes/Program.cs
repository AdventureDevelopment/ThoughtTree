using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using SpikeCore;
using Spike2App;

// Byte counts only, no browser: the sizes of spike 2's setup run (interop.js, setupBatch and syncWrite) recomputed for
// candidate blob buckets. Event envelopes keep ADR-087's buckets in every variant; only the blobs change.
const string SeedLabel = "thoughttree-spike-1-reference-v1";
const string ExpectedChecksum = "effc144400289563f807cb9d3afcbeba574fca375a4a4eb7a4cd0063c0f57a37";
const int EventCount = 100_000, SyncBatch = 1000;
const int KeyIdLength = 8, NonceLength = 12, TagLength = 16;

// Local blocks do not depend on the blob buckets; their stored bytes come from a setup result of spike 2.
var resultFile = args.Length > 0 ? args[0] : "../../docs/spikes/spike-2/data/results/desktop-chromium-aot.json";
var setupSizes = JsonNode.Parse(File.ReadAllText(resultFile))!["setup"]!["sizes"]!;
long BlockBytes(string name) => setupSizes[name]!["storedBytes"]!.GetValue<long>();
var layout1Blocks = BlockBytes("L1.blocks");
var layout3Blocks = BlockBytes("L3.eblocks") + BlockBytes("L3.cblocks");

int[] adr087 = [512, 1024, 2048, 4096, 8192, 16384];
var variants = new (string Name, int[] Buckets)[]
{
    ("512 (ADR-087 today)", adr087),
    ("256", [256, .. adr087]),
    ("128, 256", [128, 256, .. adr087]),
    ("128, no 256", [128, .. adr087]),
    ("64, 128, 256", [64, 128, 256, .. adr087]),
};

var seed = SplitMix64.SeedFromLabel(SeedLabel);
var builder = new DatasetGenerator.EventLogBuilder(new SplitMix64(seed), (uint)(seed >> 32));
builder.Build(EventCount);
if (builder.Shadow.Checksum() != ExpectedChecksum)
{
    throw new InvalidOperationException("dataset checksum differs from spike 1's reference");
}

var envelopes = new List<Envelope>();
foreach (var (eventId, record) in builder.Events)
{
    var (structure, content) = ContentFormat.Split(record);
    var full = JsonSerializer.SerializeToUtf8Bytes(new PayloadWrapper { Event = record }, Spike2Json.Relaxed.PayloadWrapper);
    var withoutText = JsonSerializer.SerializeToUtf8Bytes(new PayloadWrapper { Event = structure }, Spike2Json.Relaxed.PayloadWrapper);
    var blob = content == null ? null : JsonSerializer.SerializeToUtf8Bytes(content, Spike2Json.Relaxed.Content);
    envelopes.Add(new Envelope(eventId.Length, full.Length, withoutText.Length, blob?.Length, record.Type));
}

var blobs = envelopes.Where(envelope => envelope.BlobLength != null).ToList();
var batch = envelopes.Skip(EventCount - SyncBatch).ToList();
var batchBlobs = batch.Where(envelope => envelope.BlobLength != null).ToList();
var blobPlain = blobs.Sum(envelope => (long)envelope.BlobLength!.Value);
var todayStored = envelopes.Sum(envelope => Stored(envelope.FullLength, adr087, envelope.IdLength));
var eventsStored = envelopes.Sum(envelope => Stored(envelope.WithoutTextLength, adr087, envelope.IdLength));
var batchToday = batch.Sum(envelope => Stored(envelope.FullLength, adr087, envelope.IdLength));
var batchEvents = batch.Sum(envelope => Stored(envelope.WithoutTextLength, adr087, envelope.IdLength));

var report = new StringBuilder();
report.AppendLine($"Dataset: {EventCount:N0} events (checksum of spike 1's reference), {blobs.Count:N0} blobs with {Mb(blobPlain)} plaintext; sync batch: the last {SyncBatch:N0} events, {batchBlobs.Count} blobs.");
report.AppendLine($"Today (1), text inside the events: envelopes {Mb(todayStored)}, total with blocks {Mb(todayStored + layout1Blocks)}; sync batch {Kb(batchToday)}. Event envelopes without text: {Mb(eventsStored)}; blocks of (3): {Mb(layout3Blocks)}.");
var structureLengths = envelopes.Select(envelope => envelope.WithoutTextLength).Order().ToList();
report.AppendLine($"Event payloads without text: median {structureLengths[structureLengths.Count / 2]} B, largest {structureLengths[^1]} B; {Share(structureLengths.Count(length => length < 256), structureLengths.Count)} fit below 256 B, so 512 B stays the first bucket for events.");
report.AppendLine();
report.AppendLine("| Blob buckets below 512 B | Blobs padded | Blob padding overhead | Total stored, layout (3) | Against (1) | Sync batch on the wire | Against (1) | Blobs in the first bucket | Bits a blob's size reveals |");
report.AppendLine("| --- | --- | --- | --- | --- | --- | --- | --- | --- |");
foreach (var (name, buckets) in variants)
{
    var padded = blobs.Sum(envelope => (long)Padded(envelope.BlobLength!.Value, buckets));
    var total = eventsStored + layout3Blocks + blobs.Sum(envelope => Stored(envelope.BlobLength!.Value, buckets, envelope.IdLength));
    var wire = batchEvents + batchBlobs.Sum(envelope => Stored(envelope.BlobLength!.Value, buckets, envelope.IdLength));
    var sizes = blobs.Select(envelope => Padded(envelope.BlobLength!.Value, buckets)).ToList();
    report.AppendLine($"| {name} | {Mb(padded)} | {Percent(padded, blobPlain)} | {Mb(total)} | {Percent(total, todayStored + layout1Blocks)} | {Kb(wire)} | {Percent(wire, batchToday)} | {Share(sizes.Count(size => size == buckets[0]), sizes.Count)} | {Entropy(sizes):0.00} |");
}

int[] finest = [64, 128, 256, 512, 1024];
report.AppendLine();
report.AppendLine("| Event that carries the text | Blobs | Median plaintext | " + string.Join(" | ", finest.Select(bucket => $"bucket {bucket} B")) + " | larger |");
report.AppendLine("| --- | --- | --- | " + string.Join(" | ", finest.Select(_ => "---")) + " | --- |");
foreach (var group in blobs.GroupBy(envelope => envelope.Type).OrderByDescending(group => group.Count()))
{
    var padded = group.Select(envelope => Padded(envelope.BlobLength!.Value, [.. finest, 2048])).ToList();
    var lengths = group.Select(envelope => envelope.BlobLength!.Value).Order().ToList();
    var cells = finest.Select(bucket => Share(padded.Count(size => size == bucket), padded.Count));
    report.AppendLine($"| {group.Key} | {lengths.Count:N0} | {lengths[lengths.Count / 2]} B | {string.Join(" | ", cells)} | {Share(padded.Count(size => size > finest[^1]), padded.Count)} |");
}

Console.Write(report.ToString());

// The same rule as interop.js: the plaintext, one 0x80 byte, zeros up to the bucket; above the largest a multiple of it.
static int Padded(int length, int[] buckets)
{
    var needed = length + 1;
    foreach (var bucket in buckets)
    {
        if (needed <= bucket)
        {
            return bucket;
        }
    }
    var largest = buckets[^1];
    return (needed + largest - 1) / largest * largest;
}

// The same count as envelopeBytes in interop.js: ciphertext with tag, nonce, id, key id and the version byte.
static long Stored(int length, int[] buckets, int idLength) => Padded(length, buckets) + TagLength + NonceLength + idLength + KeyIdLength + 1;

// Shannon entropy of the padded sizes: on average, how much an observer learns about one blob from its size.
static double Entropy(IEnumerable<int> sizes)
{
    var counts = sizes.GroupBy(size => size).Select(group => (double)group.Count()).ToList();
    var total = counts.Sum();
    return -counts.Sum(count => count / total * Math.Log2(count / total));
}

static string Mb(long bytes) => $"{bytes / 1e6:0.0} MB";
static string Kb(long bytes) => $"{bytes / 1e3:0} kB";
static string Percent(long value, long reference) => $"{(value - reference) * 100.0 / reference:+0;-0} %";
static string Share(int count, int total) => $"{count * 100.0 / total:0} %";

internal sealed record Envelope(int IdLength, int FullLength, int WithoutTextLength, int? BlobLength, string Type);
