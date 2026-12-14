public class CsvApi
{
    private readonly string _csvPath;
    private readonly string[] _headers;

    public CsvApi(string csvPath, string defaultHeader)
    {
        _csvPath = csvPath;

        if (!File.Exists(_csvPath) || new FileInfo(_csvPath).Length == 0)
        {
            File.WriteAllText(_csvPath, defaultHeader + Environment.NewLine);
        }

        _headers = File.ReadLines(_csvPath).First().Split(';');
        if (_headers.Length == 0 ||
            _headers.Any(string.IsNullOrWhiteSpace) ||
            _headers.Distinct(StringComparer.Ordinal).Count() != _headers.Length)
        {
            throw new InvalidDataException($"Die Kopfzeile in '{_csvPath}' ist ungültig.");
        }
    }

    public IResult Get()
    {
        var records = File.ReadAllLines(_csvPath)
            .Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(ParseRecord)
            .ToList();

        return Results.Ok(records);
    }

    private Dictionary<string, string> ParseRecord(string line)
    {
        var values = line.Split(';');
        if (values.Length != _headers.Length)
        {
            throw new InvalidDataException($"Ungültige Spaltenanzahl in '{_csvPath}'.");
        }

        return _headers
            .Select((header, index) => new KeyValuePair<string, string>(header, values[index]))
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
    }
}
