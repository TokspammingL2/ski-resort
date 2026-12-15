public sealed class Produkte : CsvApi
{
    public Produkte(string contentRootPath)
        : base(Path.Combine(contentRootPath, "Produkte.csv"), "name;kategorie;preis")
    {
    }
}
