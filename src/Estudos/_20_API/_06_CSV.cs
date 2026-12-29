using System;
using System.Globalization;
using Collections;
using CsvHelper;
using CsvHelper.Configuration;
namespace DotNetApi;

public class CSVapp
{
    public static void Main(string[] args)
    {
        string baseFolder = Directory.GetCurrentDirectory() + "\\_20_API";
        string filePath = Path.Combine(baseFolder, "_06_Product.csv");

        var products = LoadProdutcsFromcvs(filePath);

        Console.WriteLine("All products");
        foreach(var item in products)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("Smart products over $200");
        foreach(var item in products.FindAll(p => p.Description.Contains("Smart") && p.Price > 200))
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("Smart products");
        foreach(var item in products.FindAll(p => p.Description.IndexOf("Smart") != -1))
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("Products with price over $200");
        foreach (var item in products.FindAll(p => p.Price > 200))
        {
            Console.WriteLine(item);
        }
    }

    public static List<Product> LoadProdutcsFromcvs(string filePath)
    {
       var config = new CsvConfiguration(CultureInfo.InvariantCulture)
       {
           PrepareHeaderForMatch = args => args.Header.ToLower(),
       };

       using (var reader = new StreamReader(filePath))
       using (var csv = new CsvReader(reader, config))
       {
          return csv.GetRecords<Product>().ToList();
       }
    }
}


