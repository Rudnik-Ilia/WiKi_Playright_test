using System;
using System.IO;
using System.Text.Json;

namespace WikipediaTests.Config;

public class TestSettings
{
    private static TestSettings? _instance;
    private static readonly object _lock = new();

    public BrowserSettings Browser { get; set; } = new();
    public WikipediaSettings Wikipedia { get; set; } = new();
    public ApiSettings Api { get; set; } = new();

    public static TestSettings Instance
    {
        get
        {
            if (_instance is null)
            {
                lock (_lock)
                {
                    _instance ??= Load();
                }
            }
            return _instance;
        }
    }

    private static TestSettings Load()
    {
        var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(configPath))
            throw new FileNotFoundException($"Config file not found: {configPath}");

        var json = File.ReadAllText(configPath);
        return JsonSerializer.Deserialize<TestSettings>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new TestSettings();
    }
}

public class BrowserSettings
{
    public int ImplicitWaitSeconds { get; set; } = 10;
    public int ExplicitWaitSeconds { get; set; } = 10;
    public bool StartMaximized { get; set; } = true;
    public int DarkModeDelayMs { get; set; } = 1000;
}

public class WikipediaSettings
{
    public string BaseUrl { get; set; } = "https://en.wikipedia.org";
    public string ArticlePath { get; set; } = "/wiki/Playwright_(software)";
    public string ApiPath { get; set; } = "/w/api.php";
    public string PageName { get; set; } = "Playwright_(software)";
    public string SectionName { get; set; } = "Debugging features";

    public string ArticleUrl => $"{BaseUrl}{ArticlePath}";
    public string ApiUrl => $"{BaseUrl}{ApiPath}";
}

public class ApiSettings
{
    public string UserAgent { get; set; } = "WikipediaTestBot/1.0";
}
