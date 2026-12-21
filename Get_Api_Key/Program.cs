string? apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new InvalidOperationException("Gemini API key not found.");
}
Console.WriteLine(apiKey);