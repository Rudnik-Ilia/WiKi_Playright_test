# Wikipedia Automation Tests

C# Selenium tests for [Playwright Wikipedia page](https://en.wikipedia.org/wiki/Playwright_(software)).

## Structure

```
├── Adapters/UiContentExtractor.cs    # UI content extraction adapter
├── Api/WikipediaApiClient.cs         # MediaWiki API (implements IContentExtractor)
├── Base/TestBase.cs                  # Selenium setup
├── Config/
│   ├── appsettings.json              # Configuration values
│   └── TestSettings.cs               # Config reader class
├── Interfaces/IContentExtractor.cs   # Content extraction interface
├── Pages/WikipediaArticlePage.cs     # Page Object
├── Tests/
│   ├── Task1_DebuggingFeaturesTests.cs
│   ├── Task2_TechnologyLinksTests.cs
│   └── Task3_DarkModeTests.cs
└── Utils/TextNormalizer.cs
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Google Chrome](https://www.google.com/chrome/) browser
- ChromeDriver (must match your Chrome version)

## Installation

### 1. Install .NET 8 SDK

**Windows:**

Download and install from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/8.0)

Or via winget:
```bash
winget install Microsoft.DotNet.SDK.8
```

**macOS:**
```bash
brew install dotnet@8
```

**Linux (Ubuntu/Debian):**
```bash
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

Verify installation:
```bash
dotnet --version
```

### 2. Install ChromeDriver

ChromeDriver version must match your installed Chrome browser version.

**Check Chrome version:**

Open Chrome → Settings → About Chrome (e.g., `125.0.6422.60`)

**Windows (via Scoop):**
```bash
scoop install chromedriver
```

**Windows (via Chocolatey):**
```bash
choco install chromedriver
```

**macOS:**
```bash
brew install chromedriver
```

**Linux:**
```bash
sudo apt-get install chromium-chromedriver
```

**Manual download:**

Download from [ChromeDriver Downloads](https://googlechromelabs.github.io/chrome-for-testing/) and add to your PATH.

### 3. Clone and Restore Project

```bash
git clone https://github.com/YOUR_USERNAME/WikipediaTests.git
cd WikipediaTests
dotnet restore
```

## NuGet Packages

This project uses the following packages (automatically restored):

| Package | Version | Description |
|---------|---------|-------------|
| Selenium.WebDriver | 4.27.0 | Browser automation |
| NUnit | 4.1.0 | Testing framework |
| NUnit3TestAdapter | 4.5.0 | Test adapter for dotnet test |
| Microsoft.NET.Test.Sdk | 17.9.0 | Test SDK |

## Run Tests

**Run all tests:**
```bash
dotnet test
```

**Run with detailed output:**
```bash
dotnet test --logger "console;verbosity=detailed"
```

**Run specific test class:**
```bash
dotnet test --filter "FullyQualifiedName~Task1_DebuggingFeaturesTests"
dotnet test --filter "FullyQualifiedName~Task2_TechnologyLinksTests"
dotnet test --filter "FullyQualifiedName~Task3_DarkModeTests"
```

**Run with test results file:**
```bash
dotnet test --logger "trx;LogFileName=TestResults.trx"
```

## Test Cases

| Task | Description |
|------|-------------|
| 1 | Extract "Debugging features" via UI & API, compare unique word counts |
| 2 | Validate all Microsoft dev tools are text links |
| 3 | Change to Dark mode, verify CSS color-scheme |

## Configuration

Test settings can be modified in `Config/appsettings.json`:

```json
{
  "Browser": {
    "ImplicitWaitSeconds": 10,
    "ExplicitWaitSeconds": 10,
    "StartMaximized": true
  },
  "Wikipedia": {
    "BaseUrl": "https://en.wikipedia.org",
    "ArticlePath": "/wiki/Playwright_(software)"
  }
}
```

## Troubleshooting

**ChromeDriver version mismatch:**
```
SessionNotCreatedException: session not created: This version of ChromeDriver only supports Chrome version XXX
```
→ Update ChromeDriver to match your Chrome browser version.

**ChromeDriver not found:**
```
DriverServiceNotFoundException: The chromedriver file does not exist
```
→ Ensure ChromeDriver is installed and added to PATH.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
