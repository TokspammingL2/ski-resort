var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var contentRoot = app.Environment.ContentRootPath;
var products = new Produkte(contentRoot);
var hotels = new Hotel(contentRoot);

app.MapGet("/", () => "Hello World!");
app.MapGet("/skikarte", Skikarte.Get);
app.MapGet("/products", products.Get);
app.MapGet("/hotel", hotels.Get);
app.MapPost("/products", products.Post);
app.MapPost("/hotel", hotels.Post);

app.Run();
