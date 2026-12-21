using Google.GenAI;
using System.Text.Json;

Console.Write("Enter your message: ");
string? prompt = Console.ReadLine();

string model = "gemini-3.5-flash-lite";
string? apikey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

if (string.IsNullOrWhiteSpace(apikey))
{
    Console.WriteLine("ERROR: GEMINI_API_KEY not found!");
    Console.WriteLine("Please configure your environment variable.");
    return;
}

Console.WriteLine("\n========== REQUEST DETAILS ==========");

Console.WriteLine($"Model  : {model}");
Console.WriteLine($"Prompt : {prompt}");

var client = new Client(apiKey: apikey); // Entry point for the Gemini API client

try 
{
    Console.WriteLine("\n========== Generate content ==========");

    var response = await client.Models.GenerateContentAsync(
        model: model,
        contents: prompt
    );

    Console.WriteLine("\n========== GENERATED TEXT ==========");

    Console.WriteLine(response.Text ?? "No text returned.");

    Console.WriteLine("\n========== RESPONSE INFORMATION ==========");
    Console.WriteLine($"Response ID       : {response.ResponseId ?? "N/A"}");
    Console.WriteLine($"Model Version     : {response.ModelVersion ?? "N/A"}");
    Console.WriteLine($"Candidate Count   : {response.Candidates?.Count ?? 0}");

    Console.WriteLine("\n========== CANDIDATE(AI/Gemini) DETAILS ==========");

    if (response.Candidates != null)
    {
        foreach (var candidate in response.Candidates)
        {
            Console.WriteLine($"Index        : {candidate.Index}");
            Console.WriteLine($"Finish Reason: {candidate.FinishReason}");
            Console.WriteLine($"Content Role : {candidate.Content?.Role}");

        }
    }

    Console.WriteLine("\n========== TOKEN USAGE METADATA ==========");

    var usage = response.UsageMetadata;
    if (usage != null)
    {
        Console.WriteLine($"Prompt Tokens          : {usage.PromptTokenCount}");
        Console.WriteLine($"Output Tokens          : {usage.CandidatesTokenCount}");
        Console.WriteLine($"Total Tokens           : {usage.TotalTokenCount}");
        Console.WriteLine($"Tool Use Prompt Tokens : {usage.ToolUsePromptTokenCount}");
        Console.WriteLine($"Initial Prompt Tokens  : {usage.InitialPromptTokenCount}");

    }
    else
    {
        Console.WriteLine("Usage metadata not available.");
    }

    Console.WriteLine("\n========== COMPLETE RESPONSE JSON ==========");

    Console.WriteLine(
        JsonSerializer.Serialize(
            response,
            new JsonSerializerOptions { WriteIndented = true }
        )
        );

}
catch (Exception ex)
{
    Console.WriteLine("\n========== ERROR DETAILS ==========");
    Console.WriteLine($"Exception Type : {ex.GetType().FullName}");
    Console.WriteLine($"Error Message  : {ex.Message}");
    Console.WriteLine($"Stack Trace    : {ex.StackTrace}");
}
finally
{
    Console.WriteLine("\nPress any key to exit...");
    Console.ReadKey();
}