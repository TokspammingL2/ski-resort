var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var products = new CsvApi(
    Path.Combine(app.Environment.ContentRootPath, "Produkte.csv"),
    "name;kategorie;preis");
var hotels = new CsvApi(
    Path.Combine(app.Environment.ContentRootPath, "hotel.csv"),
    "ort;preis;zimmer;tage");

Console.WriteLine("Booting SkiResort Software ...");

app.MapGet("/", () => "Hello World!");
app.MapGet("/products", products.Get);
app.MapPost("/products", products.Post);
app.MapGet("/hotel", hotels.Get);
app.MapPost("/hotel", hotels.Post);
app.MapGet("/skikarte", Skikarte.Get);

app.Run();
