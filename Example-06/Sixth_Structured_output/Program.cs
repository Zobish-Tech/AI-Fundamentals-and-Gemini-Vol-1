using Google.GenAI;
using System.Text.Json;

Console.OutputEncoding = System.Text.Encoding.UTF8;
string? apiKey =
    Environment.GetEnvironmentVariable("GEMINI_API_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("API Key not found.");
    return;
}
var client = new Client(apiKey: apiKey);
string prompt = """
Suggest a laptop for a .NET developer
under ₹70,000.

Return product name, price, currency,
processor, RAM, recommendation and rating.
""";
// Structured Output Schema
var config = new Google.GenAI.Types.GenerateContentConfig
{
    ResponseMimeType = "application/json",
    ResponseSchema = new Google.GenAI.Types.Schema
    {
        Type = Google.GenAI.Types.Type.Object,
        Properties = new Dictionary<string, Google.GenAI.Types.Schema>
        {
            ["productName"] = new()
            {
                Type = Google.GenAI.Types.Type.String
            },
            ["price"] = new()
            {
                Type = Google.GenAI.Types.Type.Number
            },
            ["currency"] = new()
            {
                Type = Google.GenAI.Types.Type.String
            },
            ["processor"] = new()
            {
                Type = Google.GenAI.Types.Type.String
            },
            ["ram"] = new()
            {
                Type = Google.GenAI.Types.Type.String
            },
            ["recommendation"] = new()
            {
                Type = Google.GenAI.Types.Type.String
            },
            ["rating"] = new()
            {
                Type = Google.GenAI.Types.Type.Number
            }
        },
        Required = new List<string>
        {
            "productName",
            "price",
            "currency",
            "processor",
            "ram",
            "recommendation",
            "rating"
        }

    }

};
Console.WriteLine("========== USER PROMPT ==========");
Console.WriteLine(prompt);

Console.WriteLine("\n========== GEMINI RESPONSE ==========");

var response = await client.Models.GenerateContentAsync(
    model: "gemini-3.5-flash-lite",
    contents: prompt,
    config: config
);

Console.WriteLine(response.Text);

Console.WriteLine("\n========== TOKEN USAGE ==========");

Console.WriteLine(
    $"Input Tokens: {response.UsageMetadata?.PromptTokenCount}");

Console.WriteLine(
    $"Output Tokens: {response.UsageMetadata?.CandidatesTokenCount}");

Console.WriteLine(
    $"Total Tokens: {response.UsageMetadata?.TotalTokenCount}");

Console.WriteLine("\n========== JSON DESERIALIZATION ==========");

// Convert JSON response into a C# object
if (!string.IsNullOrWhiteSpace(response.Text))
{
    var product = JsonSerializer.Deserialize<ProductInfo>(
        response.Text,
        new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    if (product != null)
    {
        Console.WriteLine($"Product: {product.ProductName}");
        Console.WriteLine($"Price: {product.Currency} {product.Price}");
        Console.WriteLine($"Processor: {product.Processor}");
        Console.WriteLine($"RAM: {product.Ram}");
        Console.WriteLine($"Recommendation: {product.Recommendation}");
        Console.WriteLine($"Rating: {product.Rating}");
    }


}

// C# Model
public class ProductInfo
{
    public string? ProductName { get; set; }
    public double Price { get; set; }
    public string? Currency { get; set; }
    public string? Processor { get; set; }
    public string? Ram { get; set; }
    public string? Recommendation { get; set; }
    public double Rating { get; set; }
}


