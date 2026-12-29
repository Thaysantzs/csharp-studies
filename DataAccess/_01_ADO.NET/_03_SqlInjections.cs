using System;
using System.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace ADO.NET;

public class SqlInjectionApp
{
    public static void Main(string[] args)
    {
        while (true)
        {
            Console.Write("Product ID: ");
            string? ProductID = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(ProductID))
            {
                break;
            }

            // What if the attacker type:
            // 1; UPDATE Products SET UnitPrice = 18 WHERE ProductId = 1; --

            //PrintProductDataWrong(ProductID);
            PrintProductData(ProductID);
        }
    }

    public static void PrintProductData(string productId)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        string? primaryDb = configuration.GetConnectionString("PrimaryDatabase");

        try
        {
            string query = @$"SELECT ProductID, ProductName, UnitPrice 
                      FROM Products 
                      WHERE ProductID = @productId";

            using (var connection =  new SqlConnection(primaryDb))
            {
                connection.Open();
                Console.WriteLine("\nConnection success!\n");

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@productId", productId);
                    using(var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.Write($"ID: {reader["ProductID"]}; ");
                            Console.Write($"Name: {reader["ProductName"]}; ");
                            Console.WriteLine($"Price: {reader["UnitPrice"]}");
                        }
                    }
                }
            }
        }catch(SqlException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        
    }

    public static void PrintProductDataWrong(string productID)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        string? primaryDb = configuration.GetConnectionString("PrimaryDatabase");


        try
        {
            string query = @$"
                SELECT ProductID, ProductName, UnitPrice
                FROM Products
                WHERE ProductID = {productID}";

            using (var connection =  new SqlConnection(primaryDb))
            {
                connection.Open();
                Console.WriteLine("\nConnection success!\n");

                using (var command = new SqlCommand(query, connection))
                {
                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.Write($"ID: {reader ["ProductID"]}; ");
                            Console.Write($"Name: {reader["ProductName"]}; ");
                            Console.WriteLine($"Price: {reader["UnitPrice"]}");
                        }
                    }
                }
            }
        }catch(SqlException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}