using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
 
Console.WriteLine("Booting Coffeeshop Software ...");
{
string inhalt = File.ReadAllText("C:/Users/tkloc/Documents/01_schule/3.Klasse/APR/C#/WolfsCoffee/Produkte.csv");
Console.WriteLine(inhalt);
}
 
IResult AllProducts()
{
    string[] inhalt = File.ReadAllLines("C:/Users/tkloc/Documents/01_schule/3.Klasse/APR/C#/WolfsCoffee/Produkte.csv");


    Console.WriteLine(inhalt);
    var products = new List<object>();

    for(int i =1; i < inhalt.Length; i++)

    {
        string[] felder = inhalt[i].Split(",");
        Console.WriteLine(felder[0]);

        products.Add(new{
            name = felder[0],
            kategorie = felder[1],
            preis = felder[2]
        });
    }

    return Results.Json(products);
}
 
string SingleProduct(string name)
{
    string[] zeillen = File.ReadAllLines("C:/Users/tkloc/Documents/01_schule/3.Klasse/APR/C#/WolfsCoffee/Produkte.csv");
   
    
    int korrekter_intex = 0;
 
    for (int i=0; i < zeillen.Length; i++)
    {
        Console.WriteLine("Wert von i ..." + i);
        Console.WriteLine("Print Zeile ..." + zeillen[i]);

       if (name == zeillen[i].Split(",")[0])
        {
            korrekter_intex = i;
        }

    }
 
    string[] zellen = zeillen[korrekter_intex].Split(",");

    return  zellen[0];
 
}
 
string KatergorieSuche (string katergorie_name)

{
    string[] zeillen = File.ReadAllLines("C:/Users/tkloc/Documents/01_schule/3.Klasse/APR/C#/WolfsCoffee/Produkte.csv");
   
    
    int korrekter_intex = 0;
 
    for (int i=0; i < zeillen.Length; i++)
    {
        
       if (katergorie_name == zeillen[i].Split(",")[1])
        {
            korrekter_intex = i;
            Console.WriteLine ("Name gefunden: "+ katergorie_name);
        }

    }
 
    string[] zellen = zeillen[korrekter_intex].Split(",");

    return  zellen[0];

    
}

IResult ProduktAnlegen(JsonElement produkt)
{

    string name = produkt.GetProperty("name").GetString();
    Console.WriteLine(name);

    string kategegorie = produkt.GetProperty("kategorie").GetString();
    Console.WriteLine(kategegorie);

    int preis = produkt.GetProperty("preis").GetInt16();
    Console.WriteLine(preis);

    if(preis < 0)
    {
        
    }

    string csv_zeile = name + "," + kategegorie + "," + preis.ToString();
    File.AppendAllText("C:/Users/tkloc/Documents/01_schule/3.Klasse/APR/C#/WolfsCoffee/Produkte.csv", csv_zeile + Environment.NewLine);
    
    return Results.Json(produkt, statusCode:201);
}

app.MapGet("/all", AllProducts);
app.MapGet("/products/{name}", SingleProduct);
app.MapGet("/katergorie/{katergorie_name}", KatergorieSuche);
 
app.MapPost ("/new", ProduktAnlegen);




app.Run();
 
 