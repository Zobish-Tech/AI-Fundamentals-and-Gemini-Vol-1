using System.Net.Http.Json;
using System.Text.Json;

// 1. Setup API Key and Model

string apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? "YOUR_API_KEY_HERE";
string model = "gemini-3.5-flash-lite";
string url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";

// 2. Build the JSON payload structure required by Gemini
var requestBody = new
{
    contents = new[]
    {
        new
        {
            parts = new[]
            {
                new { text = "Hi, my name is Zobish. How can I get started with AI as a .NET developer?" }
            }
        }
    }
};

// 3. Send the POST request using built-in HttpClient
using var client = new HttpClient();
client.DefaultRequestHeaders.Add("x-goog-api-key", apiKey);

HttpResponseMessage response = await client.PostAsJsonAsync(url, requestBody);

if (!response.IsSuccessStatusCode)
{
    string error = await response.Content.ReadAsStringAsync();
    Console.WriteLine($"Error ({response.StatusCode}): {error}");
    return;
}

// 4. Parse the JSON response to extract the generated text
using JsonDocument doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
string? reply = doc.RootElement
    .GetProperty("candidates")[0]
    .GetProperty("content")
    .GetProperty("parts")[0]
    .GetProperty("text")
    .GetString();

Console.WriteLine(reply);
