using System.Text;
using System.Text.Json;

var root = @"C:\Users\Carly\.cursor\projects\d-Workspace-Projects\agent-transcripts";
var files = Directory.GetFiles(root, "*.jsonl", SearchOption.AllDirectories)
    .OrderBy(f => File.GetLastWriteTimeUtc(f))
    .ThenBy(f => f, StringComparer.OrdinalIgnoreCase)
    .ToList();

var writes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
var replaces = new List<(string Path, string Old, string New, string Source)>();

foreach (var file in files)
{
    foreach (var line in File.ReadLines(file, Encoding.UTF8))
    {
        if (!line.Contains("IssueReport-Rewrite", StringComparison.OrdinalIgnoreCase)) continue;
        JsonDocument doc;
        try { doc = JsonDocument.Parse(line); }
        catch { continue; }
        using (doc)
        {
            if (!doc.RootElement.TryGetProperty("message", out var msg)) continue;
            if (!msg.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array) continue;
            foreach (var item in content.EnumerateArray())
            {
                if (!item.TryGetProperty("type", out var t) || t.GetString() != "tool_use") continue;
                if (!item.TryGetProperty("name", out var nameEl)) continue;
                if (!item.TryGetProperty("input", out var input)) continue;
                if (!input.TryGetProperty("path", out var pathEl)) continue;
                var path = pathEl.GetString() ?? "";
                if (!path.Contains("IssueReport-Rewrite", StringComparison.OrdinalIgnoreCase)) continue;
                var tool = nameEl.GetString();
                if (tool == "Write" && input.TryGetProperty("contents", out var contentsEl))
                    writes[path] = contentsEl.GetString() ?? "";
                else if (tool == "StrReplace" && input.TryGetProperty("old_string", out var oldEl) && input.TryGetProperty("new_string", out var newEl))
                    replaces.Add((path, oldEl.GetString() ?? "", newEl.GetString() ?? "", Path.GetFileName(file)));
            }
        }
    }
}

var restored = new List<string>();
foreach (var kv in writes)
{
    var dir = Path.GetDirectoryName(kv.Key);
    if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
    File.WriteAllText(kv.Key, kv.Value, new UTF8Encoding(false));
    restored.Add(kv.Key);
}

var applied = 0; var skipped = 0;
foreach (var r in replaces)
{
    if (!File.Exists(r.Path)) { skipped++; continue; }
    var text = File.ReadAllText(r.Path, Encoding.UTF8);
    if (!text.Contains(r.Old)) { skipped++; continue; }
    text = text.Replace(r.Old, r.New);
    File.WriteAllText(r.Path, text, new UTF8Encoding(false));
    applied++;
}

Console.WriteLine($"TRANSCRIPTS={files.Count} WRITES={writes.Count} REPLACE_APPLIED={applied} REPLACE_SKIPPED={skipped}");
var groups = restored
    .Select(p => {
        if (p.Contains("00_SingleSourceOfTruth")) return "spec";
        if (p.Contains("30_SystemDesign")) return "schema";
        if (p.Contains("db-scripts")) return "db";
        if (p.Contains("40_Development\\issue-report-site") && p.EndsWith(".md")) return "devdoc";
        if (p.EndsWith("README.md")) return "readme";
        return "other";
    })
    .GroupBy(x => x).Select(g => $"{g.Key}={g.Count()}");
Console.WriteLine(string.Join(" ", groups));
foreach (var p in restored.Where(p => p.Contains("00_SingleSourceOfTruth") || p.Contains("30_SystemDesign") || p.Contains("db-scripts") || p.EndsWith("README.md") || p.Contains("WORKFLOW") || p.Contains("SERVICE-CONTRACTS")).OrderBy(p=>p))
    Console.WriteLine(p);
