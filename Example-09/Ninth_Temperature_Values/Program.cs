using Google.GenAI;
using Google.GenAI.Types;
string? apiKey =
    System.Environment.GetEnvironmentVariable("GEMINI_API_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("API Key not found.");
    return;
}
var client = new Client();
double[] temperatures = { 0.0, 0.5, 1.0, 1.5 };
string prompt = "Write a creative two-line story about a robot.";

foreach (double temperature in temperatures)
{
    var response = await client.Models.GenerateContentAsync(
        model: "gemini-3.5-flash-lite",
        contents: prompt,
        config: new GenerateContentConfig
        {
            Temperature = (float)temperature
        }
    );

    Console.WriteLine($"Temperature: {temperature}");
    Console.WriteLine(response.Text);
    Console.WriteLine("--------------------------------");
}
