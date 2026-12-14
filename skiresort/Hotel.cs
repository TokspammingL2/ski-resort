public sealed class Hotel : CsvApi
{
    public Hotel(string contentRootPath)
        : base(Path.Combine(contentRootPath, "hotel.csv"), "ort;preis;zimmer;tage")
    {
    }
}
