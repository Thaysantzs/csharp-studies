using System;
namespace DotNetApi;

public class HttpRequestApp
{
    static async Task Main(string[] args)
    {
        await HttpGet("http://jsonplaceholder.typicode.com/posts/1");
        await HttpGet("http://jsonplaceholder.typicode.com/posts", "userId=1");
        await HttpGet("https://raw.githubusercontent.com/Thaysantzs/custom-dictionary-csharp/refs/heads/main/README.md");
        await HttpGet("https://google.com");
    }

    private static async Task HttpGet(string requestUri, string? queryString = null)
    {
        if(!string.IsNullOrWhiteSpace(queryString)) requestUri += "?" + queryString;
        using(HttpClient client = new HttpClient())
        {
            try
            {
                // Send the Get request
                HttpResponseMessage  response = await client.GetAsync(requestUri);
                // Ensure the response is successful
                response.EnsureSuccessStatusCode();
                // Read the response content
                string responseBody = await response.Content.ReadAsStringAsync();
                // Output the response
                Console.WriteLine(responseBody);
            }
            catch(HttpRequestException e)
            {
                Console.WriteLine($"Request error: {e.Message}");
            }
        }
    }
}