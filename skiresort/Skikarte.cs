using Microsoft.AspNetCore.Http;

public static class Skikarte
{
    public static IResult Get(IWebHostEnvironment environment)
    {
        var csvPath = Path.GetFullPath(
            Path.Combine(environment.ContentRootPath, "..", "skikarte.csv"));
        var lines = File.ReadAllLines(csvPath);
        var records = new List<Dictionary<string, string>>();

        if (lines.Length == 0)
        {
            return Results.Ok(records);
        }

        var headers = lines[0].Split(',');
        foreach (var line in lines.Skip(1).Where(line => !string.IsNullOrWhiteSpace(line)))
        {
            var values = line.Split(',');
            if (values.Length != headers.Length)
            {
                throw new InvalidDataException(
                    $"CSV row has {values.Length} fields; expected {headers.Length}.");
            }

            var record = new Dictionary<string, string>();
            for (var i = 0; i < headers.Length; i++)
            {
                record.Add(headers[i], values[i]);
            }

            records.Add(record);
        }

        return Results.Ok(records);
    }
}
