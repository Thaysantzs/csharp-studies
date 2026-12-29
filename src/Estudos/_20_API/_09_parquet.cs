/*using System;
using Collections;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Parquet;
using Parquet.Data;
using Parquet.Schema;
namespace DotNetApi;

public class ParquetApp
{
    public static async Task Main(string[] args)
    {
        string folder = $"{Directory.GetCurrentDirectory()}\\_20_API";
        var produtcsFromCSV = CSVapp.LoadProdutcsFromcvs(folder + "_06_Product.csv");

        // Define schema
        var schema = new ParquetSchema(
            new DataField<int>("ID"),
            new DataField<string>("Description"),
            new DataField<double>("Price")
        );

        var ids = produtcsFromCSV.Select(p => p.Id).ToArray();
        var descriptions = produtcsFromCSV.Select(p => p.Description).ToArray();
        var prices = produtcsFromCSV.Select(p => p.Price).ToArray();

        var options = new ParquetOptions
        {
            CompressionMethod = CompressionMethod.Gzip
        };

        using (var stream = File.Create(folder + "_10_Products.parquet"))
        {
            await using (var writer = await ParquetWriter.CreateAsync(
                schema,
                stream,
                options))
            {
                using (ParquetRowGroupWriter rgw = writer.CreateRowGroup())
                {
                    await rgw.WriteAsync<int>(
                        schema.DataFields[0],
                        ids
                    );

                    await rgw.WriteAsync<string>(
                        schema.DataFields[1],
                        descriptions
                    );

                    await rgw.WriteAsync<double>(
                        schema.DataFields[2],
                        prices
                    );
                }
            }
        }

    }
}*/