# AI Fundamentals and Gemini – Volume 1

Welcome to the official code repository for **AI Fundamentals and Gemini – Volume 1**, by **Zobish**.

This repository contains the practical source code and supporting resources accompanying the book. It is designed to help developers understand fundamental AI concepts and learn how to work with Google's Gemini API using C# and .NET.

## Book Cover

![AI Fundamentals and Gemini – Volume 1 Book Cover](Assets/Cover.jpg)

## Promotional Poster

![AI Fundamentals and Gemini – Volume 1 Promotional Poster](Assets/Poster.jpg)

---

## Repository Structure

The repository is organized into setup guides and numbered examples.

### Setup Guides

The `Setup-Guides` folder contains supporting resources to help readers configure and test their Gemini API integration.

| Resource | Description |
|---|---|
| [Gemini API – CMD Quick Start](Setup-Guides/CMD-Connection/Gemini-API-CMD-Quick-Start.md) | Test a Gemini API request using Windows CMD and cURL. |
| [Gemini API Key – Environment Variables](Setup-Guides/Gemini-API-Key-Setup/Gemini-API-Key-Environment-Variables.md) | Store, verify, and remove the Gemini API key using Windows PowerShell. |
| [Get_Api_Key C# Project](Setup-Guides/Gemini-API-Key-Setup/Get_Api_Key/Get_Api_Key.slnx) | Demonstrates retrieving the Gemini API key from a Windows environment variable in a .NET application. |

### Book Examples

Each numbered example demonstrates a specific concept covered in the book.

| Example | Project | Topic |
|---|---|---|
| Example-01 | First_AI_Response | First AI Response |
| Example-02 | Second_AI_SDK | Gemini SDK |
| Example-03 | Third_Normal_Prompt | Normal Prompt |
| Example-04 | Fourth_STRUCTURED_PROMPT | Structured Prompt |
| Example-05 | Fifth_Sys_Inst_Usr_Prompt | System Instructions and User Prompts |
| Example-06 | Sixth_Structured_output | Structured Output |
| Example-07 | Seventh_Context_Window | Context Window |
| Example-08 | Eighth_Chat_History | Chat History |
| Example-09 | Ninth_Temperature_Values | Temperature Values |

## Prerequisites

- Visual Studio with .NET development support
- Compatible .NET SDK
- Google Gemini API key
- Internet connection

## Getting Started

1. Clone or download this repository.
2. If you are new to Gemini API integration, start with the resources in the `Setup-Guides` folder.
3. Configure your Gemini API key securely using a Windows environment variable.
4. Open the required example's `.slnx` solution file in Visual Studio.
5. Build and run the selected project.

## API Key Security

Never hardcode your Gemini API key in source code or commit it to GitHub.

The examples use an environment variable named `GEMINI_API_KEY` to access the API key securely.

Refer to the [Environment Variables Setup Guide](Setup-Guides/Gemini-API-Key-Setup/Gemini-API-Key-Environment-Variables.md) for instructions.

## Project Structure

Each numbered example contains its corresponding Visual Studio solution, project file, and source code.

Build-generated folders and temporary Visual Studio files are excluded from version control through `.gitignore`.

---

## Book & Video Tutorials

Explore the published book and follow the video tutorials to learn AI fundamentals and practical Gemini API integration using C# and .NET.

### 📖 Get the Book

**AI Fundamentals and Gemini – Volume 1**

[Read / Get the Book on Leanpub](https://leanpub.com/ai-fundamentals-and-gemini-vol-1)

### 🎥 YouTube Tutorials

Watch practical tutorials, chapter explanations, and coding walkthroughs on the official Zobish Tech YouTube channel.

[Visit Zobish Tech on YouTube](https://www.youtube.com/@ZobishTech)

---

## About the Book

**AI Fundamentals and Gemini – Volume 1** introduces essential AI concepts and practical Gemini API integration from a developer's perspective.

This repository provides the accompanying code examples and supporting setup resources for readers.

**Author: Zobish**

---

*This repository contains source code and supporting resources only. The book manuscript is distributed separately.*