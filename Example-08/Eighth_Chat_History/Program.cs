using Google.GenAI;
using Google.GenAI.Types;

Console.WriteLine("========== GEMINI CHAT ==========");
Console.WriteLine("Type 'exit' to close the chat.\n");

string? apiKey =
 System.Environment.GetEnvironmentVariable("GEMINI_API_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("API Key not found.");
    return;
}
var client = new Client(apiKey: apiKey);

string model = "gemini-3.5-flash-lite";

// Store conversation history
var history = new List<Content>();

while (true)
{
    Console.Write("\nYou: ");

    string? userMessage = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(userMessage))
        continue;

    if (userMessage.Equals("exit",
        StringComparison.OrdinalIgnoreCase))
        break;
    // Add user message to history
    history.Add(new Content
    {
        Role = "user",
        Parts = new List<Part>
        {
            new Part { Text = userMessage }
        }
    });
    // Send complete chat history
    var response = await client.Models.GenerateContentAsync(
        model: model,
        contents: history
    );

    string aiMessage = response.Text ?? "";

    // Add AI response to history
    history.Add(new Content
    {
        Role = "model",
        Parts = new List<Part>
        {
            new Part { Text = aiMessage }
        }
    });
    Console.WriteLine("\nGemini: " + aiMessage);

    Console.WriteLine(
        $"Input Tokens: {response.UsageMetadata?.PromptTokenCount}");

    Console.WriteLine(
        $"Output Tokens: {response.UsageMetadata?.CandidatesTokenCount}");

    Console.WriteLine(
        $"Total Tokens: {response.UsageMetadata?.TotalTokenCount}");

    Console.WriteLine(
        $"Chat History Messages: {history.Count}");
    
}

Console.WriteLine("\nChat ended.");