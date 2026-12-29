using System;
using System.Text.Json;
using Collections;
namespace DotNetApi;

public class JSONApp
{
    public static void Main(string[] args)
    {
       string folder = $"{Directory.GetCurrentDirectory()}\\_20_API\\";
        var productsFromCSV = CSVapp.LoadProdutcsFromcvs(folder + "_06_Product.csv");

        // Writing the entire file at once
        string jsonSerializer = JsonSerializer.Serialize(
        productsFromCSV, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(folder + "_08_Products.json", jsonSerializer);

        // Reading the entire file at once
        string readJson = File.ReadAllText(folder + "_08_Products.json");
        List<Product> productsFromJSON = JsonSerializer.Deserialize<List<Product>>(readJson);
        foreach (var product in productsFromJSON)
        {
        Console.WriteLine(product);
        }

        // Writing in batch mode
        Task.Run(async () =>
        {
        using (FileStream fs = new FileStream(
            folder + "_08_ProductsBatch.json",
            FileMode.Create,
            FileAccess.Write,
            FileShare.None))
        using (Utf8JsonWriter writer = new Utf8JsonWriter(fs, new JsonWriterOptions { Indented = true }))
        {
            writer.WriteStartArray(); // Start JSON array
            foreach (var product in productsFromJSON)
            {
            JsonSerializer.Serialize(writer, product); // Serialize each product
            }
            writer.WriteEndArray(); // End JSON array
        }
        }).GetAwaiter().GetResult();

        // Reading in batch mode
        Task.Run(async () =>
        {
        using (FileStream fs = new FileStream(
                folder + "_08_ProductsBatch.json",
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read))
        using (JsonDocument document = await JsonDocument.ParseAsync(fs))
        {
            foreach (JsonElement element in document.RootElement.EnumerateArray())
            {
            Product product = JsonSerializer.Deserialize<Product>(element.GetRawText());
            Console.WriteLine(product);
            }
        }
        }).GetAwaiter().GetResult();
    }
}