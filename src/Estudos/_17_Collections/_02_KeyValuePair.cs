using System;
using System.Collections.Generic;
namespace Collections.KeyValuePair;

public class KeyValuePairApp
{
    public static void Main(string[] args)
    {
        var monday = new KeyValuePair<int, string>(1, "Monday");
        var key =  monday.Key;
        var value = monday.Value;
        Console.WriteLine($"Key: {key} - Value: {value}");

        var month = new KeyValuePair<string, string>("Dec", "December");
        Console.WriteLine($"{month.Key} = {month.Value}");

        var product1 = new Product(1, "Product 1", 450.12);
        var productKeyValuePair = new KeyValuePair<int, Product>(product1.Id, product1);
        Console.WriteLine($"Key: {productKeyValuePair.Key} => {productKeyValuePair.Value}");
    }
}