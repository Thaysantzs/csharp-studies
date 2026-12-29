using System;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Serialization;
using Collections;
namespace DotNetApi;

public class XmlApp
{
    public static void Main(string[] args)
    {
        string folder = $"{Directory.GetCurrentDirectory()}\\_20_API";
        var productsFromCSV = CSVapp.LoadProdutcsFromcvs(folder + "\\_06_Product.csv");

        WriteXml(folder + "\\_07_Products.xml", productsFromCSV);

        List<Product> productsFromXML = ReadXml(folder + "\\_07_Products.xml");

        ReadXmlInBatches(folder + "\\_07_Products.xml");

        WriteXmlInBatches(folder + "\\_07_ProductsBatches.xml", productsFromXML);
    }

    private static void WriteXmlInBatches(string filePath, IEnumerable<Product> products)
    {
        using(XmlWriter writer = XmlWriter.Create(filePath, new XmlWriterSettings{Indent = true }))
        {
            writer.WriteStartDocument();
            writer.WriteStartElement("Products");
            int i = 0;
            foreach(var product in products)
            {
                writer.WriteStartElement("Product");
                writer.WriteElementString("ID", product.Id.ToString());
                writer.WriteElementString("Description", product.Description);
                writer.WriteElementString("Price", product.Price.ToString());

                writer.WriteEndElement(); // Close Product
                i++;
                if(i % 10 == 0)
                {
                    writer.Flush(); // Explain this
                }
            }

            writer.WriteEndElement(); // Close Products
            writer.WriteEndDocument();
        }
    }

    private static void ReadXmlInBatches(string filePath)
    {
        using(XmlReader reader = XmlReader.Create(filePath))
        {
            while (reader.Read())
            {
                if(reader.NodeType == XmlNodeType.Element && reader.Name == "Product")
                {
                    int id = 0;
                    string description = "";
                    double price = 0;
                    while (reader.Read())
                    {
                        if(reader.NodeType == XmlNodeType.Element)
                        {
                            if(reader.Name == "ID")
                            {
                                id = reader.ReadElementContentAsInt();
                            }else if(reader.Name == "Description")
                            {
                                description = reader.ReadElementContentAsString();
                            }else if(reader.Name == "Price")
                            {
                                price = reader.ReadElementContentAsDouble();
                            }
                        }else if(reader.NodeType == XmlNodeType.EndElement && reader.Name == "Product")
                        {
                            break; // End of Product element
                        }
                    }
                    var product = new Product(id, description, price);
                    Console.WriteLine(product);
                }
            }
        }
    }

    private static List<Product> ReadXml(string filePath)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(List<Product>));
        using(StreamReader reader = new StreamReader(filePath))
        {
            return (List<Product>)serializer.Deserialize(reader);
        }
    }

    private static void WriteXml(string filePath, List<Product> products)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(List<Product>));
        using(StreamWriter writer = new StreamWriter(filePath))
        {
            serializer.Serialize(writer, products);
        }
    }
}