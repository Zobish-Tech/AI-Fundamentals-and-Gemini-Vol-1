using Google.GenAI;
using System.Diagnostics;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// =============================================
//  GOOD / STRUCTURED PROMPT
// =============================================

Console.WriteLine("\n========== GOOD PROMPT PROGRAM ==========");

string model = "gemini-3.5-flash-lite";

// Five Prompt Engineering Fields

string role = "You are an experienced .NET teacher.";

string context = """
    The learner is a beginner in programming.
    They know basic C# but are new to Artificial Intelligence.
    """;
string task = """
    Explain Artificial Intelligence and how it works.
    """;
string constraints = """
    Use simple English.
    Avoid complex technical words.
    Keep the explanation beginner-friendly.
    Include practical examples.
    """;
string outputFormat = """
    Return the answer in this format:

    1. Definition
    2. How it works
    3. Three practical examples
    4. Short conclusion
    """;

// Build final prompt

string prompt = $"""
    ROLE:
    {role}

    CONTEXT:
    {context}

    TASK:
    {task}

    CONSTRAINTS:
    {constraints}

    OUTPUT FORMAT:
    {outputFormat}
    """;
Console.WriteLine($"Model: {model}");

Console.WriteLine("\n========== FIVE PROMPT FIELDS ==========");
Console.WriteLine($"1. ROLE:\n{role}");
Console.WriteLine($"\n2. CONTEXT:\n{context}");
Console.WriteLine($"\n3. TASK:\n{task}");
Console.WriteLine($"\n4. CONSTRAINTS:\n{constraints}");
Console.WriteLine($"\n5. OUTPUT FORMAT:\n{outputFormat}");

Console.WriteLine("\n========== FINAL PROMPT ==========");

Console.WriteLine(prompt);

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

    Console.WriteLine("\n========== PROGRAM COMPLETED ==========");
}

catch (Exception ex)
{
    Console.WriteLine("\n========== ERROR ==========");
    Console.WriteLine(ex.Message);
}
