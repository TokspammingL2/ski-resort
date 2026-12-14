using System.Text.Json;

public sealed class CsvApi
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
        var lines = File.ReadAllLines(_csvPath);
        var records = lines
            .Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(ParseRecord)
            .ToList();

        return Results.Ok(records);
    }

    public IResult Post(JsonElement record)
    {
        if (record.ValueKind != JsonValueKind.Object)
        {
            return Results.BadRequest("Der Request muss ein JSON-Objekt enthalten.");
        }

        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var header in _headers)
        {
            if (!record.TryGetProperty(header, out var value) ||
                value.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(value.GetString()))
            {
                return Results.BadRequest($"Das Feld '{header}' muss ausgefüllt sein.");
            }

            var text = value.GetString()!.Trim();
            if (text.Contains(';') || text.Contains('\r') || text.Contains('\n'))
            {
                return Results.BadRequest($"Das Feld '{header}' darf keine Semikolons oder Zeilenumbrüche enthalten.");
            }

            values.Add(header, text);
        }

        var csvLine = string.Join(";", _headers.Select(header => values[header]));
        File.AppendAllText(_csvPath, csvLine + Environment.NewLine);

        return Results.Json(values, statusCode: StatusCodes.Status201Created);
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
