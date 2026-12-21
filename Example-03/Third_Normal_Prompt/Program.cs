using Google.GenAI;
using System.Diagnostics;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// =============================================
// PROGRAM 1: NORMAL PROMPT
// =============================================

Console.WriteLine("\n========== NORMAL PROMPT PROGRAM ==========");

string model = "gemini-3.5-flash-lite";
string prompt = "Explain Artificial Intelligence in simple language.";

Console.WriteLine($"Model: {model}");
Console.WriteLine($"Prompt: {prompt}");

string? apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("\nERROR: GEMINI_API_KEY not configured.");
    return;
}

try
{
    var client = new Client(apiKey: apiKey);

    Console.WriteLine("\n========== INPUT TOKEN COUNT ==========");

    var tokenCount = await client.Models.CountTokensAsync(
        model: model,
        contents: prompt
    );
    Console.WriteLine($"Input Tokens: {tokenCount.TotalTokens}");

    Console.WriteLine("\n========== GEMINI RESPONSE ==========");

    var response = await client.Models.GenerateContentAsync(
        model: model,
        contents: prompt
    );

    Console.WriteLine("\n========== GENERATED ANSWER ==========");
    Console.WriteLine(response.Text);

    Console.WriteLine("\n========== RESPONSE DETAILS ==========");

    Console.WriteLine($"Response ID: {response.ResponseId}");
    Console.WriteLine($"Model Version: {response.ModelVersion}");

    Console.WriteLine("\n========== TOKEN USAGE ==========");

    var usage = response.UsageMetadata;

    if (usage != null)
    {
        Console.WriteLine($"Input Tokens: {usage.PromptTokenCount}");
        Console.WriteLine($"Output Tokens: {usage.CandidatesTokenCount}");
        Console.WriteLine($"Total Tokens: {usage.TotalTokenCount}");
    }

    Console.WriteLine("\n========== PROGRAM COMPLETED ==========");


}
catch (Exception ex)
{
    Console.WriteLine("\n========== ERROR ==========");
    Console.WriteLine(ex.Message);
}

