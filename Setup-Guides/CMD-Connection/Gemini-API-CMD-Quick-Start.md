\# Gemini API – Quick Test Using Windows CMD



This guide explains how to test Google's Gemini API directly from Windows Command Prompt (CMD) using `curl`.



You can use this method to verify your Gemini API key and model before integrating Gemini into a .NET application.



\## 1. Prerequisites



\- Windows 10 or Windows 11

\- Internet connection

\- Gemini API key from Google AI Studio

\- `curl` available in Windows CMD



\## 2. Select a Gemini Model



Choose a model ID supported by your Gemini API key.



Example model IDs:



\- `gemini-3.5-flash-lite`

\- `gemini-2.5-flash-lite`



Model availability may change. Always verify the currently available model IDs in the official Gemini API documentation.



\## 3. Configure Model and API Key



Open Windows CMD and execute the following commands.



\*\*Set the model:\*\*



```cmd

set "MODEL=gemini-3.5-flash-lite"

```



\*\*Set your API key:\*\*



Replace `YOUR\_API\_KEY\_HERE` with your own Gemini API key.



```cmd

set "GEMINI\_API\_KEY=YOUR\_API\_KEY\_HERE"

```



These environment variables are available in the current CMD session.



\## 4. Send Your First Gemini API Request



Copy and execute this complete command in CMD:



```cmd

curl "https://generativelanguage.googleapis.com/v1beta/models/%MODEL%:generateContent?key=%GEMINI\_API\_KEY%" -H "Content-Type: application/json" -d "{\\"contents\\":\[{\\"parts\\":\[{\\"text\\":\\"Hi, my name is Zobish. How can I get started with AI as a .NET developer? Keep it short.\\"}]}]}"

```



\## 5. Expected Result



If the API key and model are valid, Gemini will return a JSON response containing generated text.



The response generally includes:



\- Candidate information

\- Generated content

\- Text response

\- Token usage metadata



\## 6. Change the Gemini Model



To test another supported model, update the MODEL variable.



For example:



```cmd

set "MODEL=gemini-2.5-flash-lite"

```



Then execute the same `curl` request again.



You do not need to change the API key if it is valid for the selected model.



\## 7. Important Security Notes



\- Never publish your actual API key in GitHub repositories.

\- Never share your API key publicly.

\- Do not include API keys in screenshots or tutorial videos.

\- Use your own API key instead of copying someone else's key.

\- The example uses CMD session variables; they are not permanent Windows environment variables.

\- Close the CMD window when you finish testing.



\## Official Documentation



Gemini API documentation:



https://ai.google.dev/gemini-api/docs



Google AI Studio:



https://aistudio.google.com/



\---



\*\*Author: Zobish\*\*



\*Part of the practical learning resources for AI Fundamentals and Gemini – Volume 1.\*

