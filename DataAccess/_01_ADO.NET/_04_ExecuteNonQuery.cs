using System;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace ADO.NET;

public class ExecuteNonQueryApp
{
    public static void Main(string[] args){
        while (true)
        {
            Console.Write($"Product ID (Flag = 0): ");
            int productId = int.Parse(Console.ReadLine());
            if(productId == 0) break;
            SqlInjectionApp.PrintProductData(productId.ToString());
            Console.Write("Percentage: ");
            double percentage = double.Parse(Console.ReadLine());
            if(UpdateproductPrice(productId, percentage)){
                SqlInjectionApp.PrintProductData(productId.ToString());
            }
        }

        Console.Write("Percentage for all Products: ");
        double productsPercentage = double.Parse(Console.ReadLine());
        int count = UpdateproductPrices(productsPercentage);
        Console.WriteLine($"{count} products update");

        Console.WriteLine(UpdatePrices(25));
        Console.WriteLine(UpdatePrices(10, 1));
    }

    private static int UpdatePrices(double percentage, int? productId = null)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        string? primaryDb = configuration.GetConnectionString("PrimaryDatabase");

        StringBuilder query  = new StringBuilder();
        query.Append(@"UPDATE Products
                        SET UnitPrice = UnitPrice *(1 + @Percentage / 100)");
        if (productId.HasValue)
        {
            query.Append(" WHERE ProductID = @productId");
        }

        using (var connection = new SqlConnection(primaryDb))
        {
            connection.Open();
            using (var command = new SqlCommand(query.ToString(), connection))
            {
                command.Parameters.AddWithValue("@Percentage", percentage);
                if (productId.HasValue)
                {
                    command.Parameters.AddWithValue("@productId", productId);
                }
                return command.ExecuteNonQuery();
            }
        }
    }

    private static int UpdateproductPrices(double productsPercentage)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        string? primaryDb = configuration.GetConnectionString("PrimaryDatabase");

        string query = @"UPDATE Products
                            SET UnitPrice = UnitPrice *(1 + @percentage / 100)";
        using (var connection = new SqlConnection(primaryDb))
        {
            connection.Open();
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Percentage", productsPercentage);
                return command.ExecuteNonQuery();
            }
        }
    }

    private static bool UpdateproductPrice(int productId, double percentage)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        string? primaryDb = configuration.GetConnectionString("PrimaryDatabase");



        string query = @"UPDATE Products
                            SET UnitPrice = UnitPrice * (1 + @percentage / 100)
                            WHERE ProductID = @productId";
        using (var connection = new SqlConnection(primaryDb))
        {
            connection.Open();
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@productId", productId);
                command.Parameters.AddWithValue("@percentage", percentage);
                return command.ExecuteNonQuery() != 0;
            }
        }
    }
}