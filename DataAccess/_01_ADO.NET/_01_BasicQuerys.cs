using System;
using System.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace ADO.NET;


public class BasicQuerys
{
    public static void Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        string? primaryDb = configuration.GetConnectionString("PrimaryDatabase");

        string query = "SELECT EmployeeID, FirstName, LastName FROM Employees";
        try
        {
            using (SqlConnection connection = new SqlConnection(primaryDb))
            {
                connection.Open();
                using (SqlCommand command  = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader  = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.Write($"ID: {reader["EmployeeID"]} ");
                            Console.Write($"Name: {reader["FirstName"]} ");
                            Console.WriteLine($"Last Name: {reader["LastName"]}");
                        }
                    }
                }
            }
        } catch(SqlException ex)
        {
            Console.WriteLine($"Erro ao conectar ao banco: {ex.Message}");
        }
    }
}