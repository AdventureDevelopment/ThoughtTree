using System.Text;
using System.Text.Json;
using SpikeCore;
using Spike2App;

// Byte counts only, no browser. Part 1: what a 64-byte device signature per event payload and per content blob adds
// to stored size and sync bytes (ADR-087 buckets), for two placements inside the encryption. Part 2: the pairing code
// of spike 1 (T9) with a single-use, expiring vouching token, against the QR size of ADR-087.
const string SeedLabel = "thoughttree-spike-1-reference-v1";
const string ExpectedChecksum = "effc144400289563f807cb9d3afcbeba574fca375a4a4eb7a4cd0063c0f57a37";
const int EventCount = 100_000, SyncBatch = 1000, SignatureLength = 64;
const int KeyIdLength = 8, NonceLength = 12, TagLength = 16;

int[] eventBuckets = [512, 1024, 2048, 4096, 8192, 16384];
int[] blobBuckets = [256, .. eventBuckets];
var placements = new (string Name, int Extra)[]
{
    ("none (unsigned)", 0),
    ("binary, 64 B in front of the payload", SignatureLength),
    ("JSON field, `,\"sig\":\"…\"` base64 (97 B)", ",\"sig\":\"\"".Length + 88),
};

var seed = SplitMix64.SeedFromLabel(SeedLabel);
var builder = new DatasetGenerator.EventLogBuilder(new SplitMix64(seed), (uint)(seed >> 32));
builder.Build(EventCount);
if (builder.Shadow.Checksum() != ExpectedChecksum)
{
    throw new InvalidOperationException("dataset checksum differs from spike 1's reference");
}

var payloads = new List<Payload>();
foreach (var (eventId, record) in builder.Events)
{
    var (structure, content) = ContentFormat.Split(record);
    var withoutText = JsonSerializer.SerializeToUtf8Bytes(new PayloadWrapper { Event = structure }, Spike2Json.Relaxed.PayloadWrapper);
    var blob = content == null ? null : JsonSerializer.SerializeToUtf8Bytes(content, Spike2Json.Relaxed.Content);
    payloads.Add(new Payload(eventId.Length, withoutText.Length, blob?.Length));
}
var blobs = payloads.Where(payload => payload.BlobLength != null).ToList();
var batch = payloads.Skip(EventCount - SyncBatch).ToList();

long EnvelopesStored(IEnumerable<Payload> list, int extra) =>
    list.Sum(payload => Stored(payload.EventLength + extra, eventBuckets, payload.IdLength)
        + (payload.BlobLength is int blobLength ? Stored(blobLength + extra, blobBuckets, payload.IdLength) : 0));
int Crossed(IEnumerable<Payload> list, int extra) =>
    list.Count(payload => Padded(payload.EventLength + extra, eventBuckets) > Padded(payload.EventLength, eventBuckets))
    + list.Count(payload => payload.BlobLength is int blobLength && Padded(blobLength + extra, blobBuckets) > Padded(blobLength, blobBuckets));

var report = new StringBuilder();
var eventLengths = payloads.Select(payload => payload.EventLength).Order().ToList();
report.AppendLine($"Dataset: {EventCount:N0} events (checksum of spike 1's reference), {blobs.Count:N0} content blobs, layout (3) of spike 2; sync batch: the last {SyncBatch:N0} events with {batch.Count(payload => payload.BlobLength != null)} blobs.");
report.AppendLine();
report.AppendLine("| Event payloads without text | Median | Largest | Beyond the 512 B bucket, unsigned | Beyond it with 64 B more |");
report.AppendLine("| --- | --- | --- | --- | --- |");
report.AppendLine($"| {eventLengths.Count:N0} | {eventLengths[eventLengths.Count / 2]} B | {eventLengths[^1]} B | {Share(eventLengths.Count(length => length + 1 > 512), eventLengths.Count)} | {Share(eventLengths.Count(length => length + SignatureLength + 1 > 512), eventLengths.Count)} |");
report.AppendLine();
report.AppendLine("| Signature inside the padded payload | Envelopes and blobs stored | Against unsigned | Payloads that move up a bucket | Sync batch on the wire | Against unsigned |");
report.AppendLine("| --- | --- | --- | --- | --- | --- |");
var unsignedStored = EnvelopesStored(payloads, 0);
var unsignedBatch = EnvelopesStored(batch, 0);
foreach (var (name, extra) in placements)
{
    var stored = EnvelopesStored(payloads, extra);
    var wire = EnvelopesStored(batch, extra);
    report.AppendLine($"| {name} | {Mb(stored)} | {Percent(stored, unsignedStored)} | {Crossed(payloads, extra):N0} of {payloads.Count + blobs.Count:N0} | {Kb(wire)} | {Percent(wire, unsignedBatch)} |");
}

// Pairing code, spike 1's layout (T9, a spike assumption): version 1 B, code kind 1 B, tree count 1 B; tree id 16, key 32,
// KeyId 8, account id 16, account secret 32, address length 2 + UTF-8; user id 16, name length 1 + UTF-8.
// Largest code of ADR-087: one tree, a name of 32 code points of 4 bytes, an address of 100 ASCII characters.
const int Header = 3, TreeAccess = 16 + 32 + 8 + 16 + 32 + 2, UserId = 16 + 1, TreeKey = 32;
var tokens = new (string Name, int Bytes, string Check)[]
{
    ("none (as ADR-087)", 0, "-"),
    ("token id 16 + expiry 4, announced in a signed event by the vouching device", 16 + 4, "every device, once the announcing event has arrived"),
    ("token id 16 + expiry 4 + vouching device id 16 + its signature 64", 16 + 4 + 16 + SignatureLength, "every device, from the code's bytes in device.joined"),
    ("token id 16 + expiry 4 + signature 64, the vouching device found by trying each device key of the tree", 16 + 4 + SignatureLength, "every device, from the code's bytes in device.joined"),
};
var keyHandovers = new (string Name, int Bytes)[]
{
    ("tree key in the code (today; also option D: a one-time key of 32 B instead)", TreeKey),
    ("option C: no key in the code, the answer comes in a second code", 0),
};
var qrLevelM = new (int Version, int Bytes, int Alphanumeric)[]
{
    (10, 213, 311), (11, 251, 366), (12, 287, 419), (13, 331, 483), (14, 362, 528), (15, 412, 600), (16, 450, 656), (17, 504, 734),
    (18, 560, 816), (19, 624, 909), (20, 666, 970), (21, 711, 1035), (22, 779, 1134), (23, 857, 1248), (24, 911, 1326), (25, 997, 1451),
};
string Smallest(int length, Func<(int Version, int Bytes, int Alphanumeric), int> capacity) =>
    qrLevelM.Where(row => length <= capacity(row)).Select(row => $"v{row.Version}").FirstOrDefault() ?? "above v25";

report.AppendLine();
report.AppendLine("| Key handover | Vouching token | Token bytes | Code bytes | Base32 characters | QR, byte mode, level M | QR, base32 alphanumeric, level M | Who can check single use |");
report.AppendLine("| --- | --- | --- | --- | --- | --- | --- | --- |");
foreach (var (handover, keyBytes) in keyHandovers)
{
    foreach (var (token, tokenBytes, check) in tokens)
    {
        var bytes = Header + TreeAccess - TreeKey + keyBytes + 100 + UserId + 32 * 4 + tokenBytes;
        var base32 = (bytes * 8 + 4) / 5;
        report.AppendLine($"| {handover} | {token} | {tokenBytes} | {bytes} | {base32} | {Smallest(bytes, row => row.Bytes)} | {Smallest(base32, row => row.Alphanumeric)} | {check} |");
    }
}
report.AppendLine();
report.AppendLine("QR capacities: ISO/IEC 18004, level M, versions 10 to 25, checked against the segno library.");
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

// Ciphertext with tag, nonce, id, key id and the version byte, as spike 2 counts an envelope.
static long Stored(int length, int[] buckets, int idLength) => Padded(length, buckets) + TagLength + NonceLength + idLength + KeyIdLength + 1;

static string Mb(long bytes) => $"{bytes / 1e6:0.0} MB";
static string Kb(long bytes) => $"{bytes / 1e3:0} kB";
static string Percent(long value, long reference) => $"{(value - reference) * 100.0 / reference:+0.0;-0.0} %";
static string Share(int count, int total) => $"{count * 100.0 / total:0.0} %";

internal sealed record Payload(int IdLength, int EventLength, int? BlobLength);
