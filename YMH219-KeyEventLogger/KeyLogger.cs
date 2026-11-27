namespace YMH219_KeyEventLogger;

public class KeyLogger
{
    private readonly List<KeyLogEntry> _entries = new();

    public IReadOnlyList<KeyLogEntry> Entries => _entries;
    public bool IsRecording { get; private set; }
    public int TotalKeyCount => _entries.Count(e => e.EventType == "Down");

    public void Start() => IsRecording = true;
    public void Stop() => IsRecording = false;
    public void Clear() => _entries.Clear();

    // Kayıt kapalıysa null döner
    public KeyLogEntry? Record(Keys key, string eventType)
    {
        if (!IsRecording) return null;

        var entry = new KeyLogEntry(DateTime.Now, key.ToString(), eventType);
        _entries.Add(entry);
        return entry;
    }

    public IEnumerable<(string Key, int Count)> TopKeys(int n = 3) =>
        _entries.Where(e => e.EventType == "Down")
                .GroupBy(e => e.KeyName)
                .Select(g => (Key: g.Key, Count: g.Count()))
                .OrderByDescending(x => x.Count)
                .Take(n);

    public void SaveToFile(string path) =>
        File.WriteAllLines(path, _entries.Select(e => e.ToString()));
}