using Google.GenAI;

string? apiKey =
    Environment.GetEnvironmentVariable("GEMINI_API_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("API Key not found.");
    return;
}

var client = new Client(apiKey: apiKey);

string model = "gemini-3.5-flash-lite";

// Conversation history
var history = new List<Google.GenAI.Types.Content>();

// First message
Console.Write("USER: ");
string? userInput1 = Console.ReadLine();

history.Add(new Google.GenAI.Types.Content
{
    Role = "user",
    Parts = new List<Google.GenAI.Types.Part>
    {

        new() { Text = userInput1 }
    }
});
var response1 = await client.Models.GenerateContentAsync(
    model: model,
    contents: history
);

history.Add(new Google.GenAI.Types.Content
{
    Role = "model",
    Parts = new List<Google.GenAI.Types.Part>
    {
        new() { Text = response1.Text }
    }
});
Console.WriteLine("AI: " + response1.Text);

// Second message
Console.Write("USER: ");
string? userInput2 = Console.ReadLine();

history.Add(new Google.GenAI.Types.Content
{
    Role = "user",
    Parts = new List<Google.GenAI.Types.Part>
    {

        new() { Text = userInput2 }
    }
});

var response2 = await client.Models.GenerateContentAsync(
    model: model,
    contents: history
);

history.Add(new Google.GenAI.Types.Content
{
    Role = "model",
    Parts = new List<Google.GenAI.Types.Part>
    {
        new() { Text = response2.Text }
    }
});

Console.WriteLine("\nAI: " + response2.Text);

// Third message
Console.Write("USER: ");
string? userInput3 = Console.ReadLine();
history.Add(new Google.GenAI.Types.Content
{
    Role = "user",
    Parts = new List<Google.GenAI.Types.Part>
    {
               new() { Text = userInput3 }
    }
});

var response3 = await client.Models.GenerateContentAsync(
    model: model,
    contents: history
);

Console.WriteLine("\nAI: " + response3.Text);

// Token usage
Console.WriteLine("\n========== TOKEN USAGE ==========");
Console.WriteLine($"Last Request Input Tokens: {response3.UsageMetadata?.PromptTokenCount}");
Console.WriteLine($"Last Response Output Tokens: {response3.UsageMetadata?.CandidatesTokenCount}");
Console.WriteLine($"Last Request Total Tokens: {response3.UsageMetadata?.TotalTokenCount}");
