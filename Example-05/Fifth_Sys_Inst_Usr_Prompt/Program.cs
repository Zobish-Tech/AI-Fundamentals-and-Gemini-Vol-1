using Google.GenAI;
using Google.GenAI.Types;
// =============================================
//  1. System Instruction
// =============================================
string systemInstruction= """
You are an experienced .NET programming teacher.

Your job is to teach programming concepts
to beginners in simple English.

Always:
- Explain concepts step by step.
- Give practical C# examples.
- Avoid unnecessary complex terminology.
- Explain code in simple language.
- Include expected output when showing code.
""";

// =============================================
//  2. User Prompt
// =============================================

string userPrompt =  """
Explain Dependency Injection in ASP.NET Core.

Show a simple example using:
1. An interface
2. A service class
3. Dependency injection registration
4. A controller

Explain how the code works.
""";
string? apiKey = System.Environment.GetEnvironmentVariable("GEMINI_API_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("API Key not found.");
    return;
}
try
{
    var client = new Client(apiKey: apiKey);

    var response = await client.Models.GenerateContentAsync(
    model: "gemini-3.5-flash-lite",
    contents: userPrompt,
    config: new GenerateContentConfig
    {
        SystemInstruction = new Content
        {
            Parts = new List<Part>
            {
                new Part { Text = systemInstruction }
            }
        }
    }
);
    Console.WriteLine("========== AI RESPONSE ==========");
    Console.WriteLine(response.Text);

    Console.WriteLine("\n========== TOKEN USAGE ==========");
    Console.WriteLine($"Input Tokens: {response.UsageMetadata?.PromptTokenCount}");
    Console.WriteLine($"Output Tokens: {response.UsageMetadata?.CandidatesTokenCount}");
    Console.WriteLine($"Total Tokens: {response.UsageMetadata?.TotalTokenCount}");


}

catch (Exception ex)
{
    Console.WriteLine("\n========== ERROR ==========");
    Console.WriteLine(ex.Message);
}

