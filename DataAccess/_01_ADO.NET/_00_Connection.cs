using System;
using Microsoft.Extensions.Configuration;
namespace ADO.NET;


public class ConnectionString
{
    private static IConfigurationRoot Configuration => new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json")
        .Build();
    

    public static string GetConnnectionString(){
        return Configuration.GetConnectionString("PrimaryDatabase");
    }
}