\# Gemini API Key – Windows Environment Variables Using PowerShell



This guide explains how to securely store, verify, and remove a Google Gemini API key using Windows User Environment Variables.



\## 1. Set the API Key



Open \*\*Windows PowerShell\*\* and run the following command:



```powershell

\[Environment]::SetEnvironmentVariable("GEMINI\_API\_KEY", "YOUR\_API\_KEY", "User")

```



Replace `YOUR\_API\_KEY` with your actual Gemini API key.



\*\*Example:\*\*



```powershell

\[Environment]::SetEnvironmentVariable("GEMINI\_API\_KEY", "YOUR\_ACTUAL\_API\_KEY", "User")

```



The API key is now stored as a Windows User Environment Variable.



\*\*Important:\*\* After setting the variable, restart Visual Studio or open a new terminal so the updated environment variable becomes available to the application.



\## 2. Verify the API Key



Run the following command in PowerShell:



```powershell

\[Environment]::GetEnvironmentVariable("GEMINI\_API\_KEY", "User")

```



This command displays the configured API key.



\*\*Security Note:\*\* Avoid sharing, publishing, or exposing the displayed API key in screenshots, videos, logs, or source code.



\## 3. Use the API Key in a .NET Application



In your C# application, retrieve the API key using:



```csharp

string apiKey = Environment.GetEnvironmentVariable("GEMINI\_API\_KEY")

&#x20;   ?? throw new InvalidOperationException(

&#x20;       "GEMINI\_API\_KEY environment variable is not configured.");

```



This allows your application to access the API key without hardcoding it in the source code.



\## 4. Delete the API Key



If you no longer need the stored API key, run this command in PowerShell:



```powershell

\[Environment]::SetEnvironmentVariable("GEMINI\_API\_KEY", $null, "User")

```



This removes the `GEMINI\_API\_KEY` User Environment Variable.



\## 5. Important Notes



\- `"User"` means the environment variable is stored for the current Windows user.

\- The setting persists across Windows sessions.

\- Restart applications or terminals to ensure they read updated environment variables.

\- Never commit real API keys to GitHub.

\- Use your own Gemini API key when running the examples.



\## Environment Variables vs. .NET Secret Manager



This guide uses \*\*Windows User Environment Variables\*\* to store the Gemini API key.



This is different from the official \*\*.NET Secret Manager\*\*.



Both approaches help keep sensitive configuration values outside your source code, but they use different storage mechanisms and workflows.



For these introductory examples, we use Windows User Environment Variables.



\---



\*\*Related Resource:\*\* \[Google AI Studio](https://aistudio.google.com/) — Create and manage your Gemini API key.



\*\*Author: Zobish\*\*

