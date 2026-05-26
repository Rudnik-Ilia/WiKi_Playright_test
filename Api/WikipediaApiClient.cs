using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using WikipediaTests.Config;
using WikipediaTests.Interfaces;

namespace WikipediaTests.Api;

public partial class WikipediaApiClient : IContentExtractor, IDisposable
{
    private readonly HttpClient _httpClient = new();
    private static TestSettings Settings => TestSettings.Instance;

    // Precompiled regex patterns
    [GeneratedRegex(@"<(script|style)[^>]*>[\s\S]*?</\1>", RegexOptions.IgnoreCase)]
    private static partial Regex ScriptStyleRegex();
    
    [GeneratedRegex(@"<sup[^>]*class=""reference""[^>]*>[\s\S]*?</sup>", RegexOptions.IgnoreCase)]
    private static partial Regex RefSupRegex();
    
    [GeneratedRegex(@"<ol[^>]*class=""[^""]*references[^""]*""[^>]*>[\s\S]*?</ol>", RegexOptions.IgnoreCase)]
    private static partial Regex RefListRegex();
    
    [GeneratedRegex(@"<div[^>]*class=""[^""]*mw-references[^""]*""[^>]*>[\s\S]*?</div>", RegexOptions.IgnoreCase)]
    private static partial Regex RefDivRegex();
    
    [GeneratedRegex(@"<[^>]+>")]
    private static partial Regex HtmlTagsRegex();
    
    [GeneratedRegex(@"\[\s*(edit|\d+)\s*\]", RegexOptions.IgnoreCase)]
    private static partial Regex EditLinksRegex();
    
    [GeneratedRegex(@"\.mw-parser-output[^}]+}")]
    private static partial Regex MwCssRegex();
    
    [GeneratedRegex(@"\{[^}]+}")]
    private static partial Regex CssBracesRegex();
    
    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    public WikipediaApiClient()
    {
        _httpClient.DefaultRequestHeaders.Add("User-Agent", Settings.Api.UserAgent);
    }

    public async Task<string> GetDebuggingFeaturesSectionAsync()
    {
        var apiUrl = Settings.Wikipedia.ApiUrl;
        var pageName = Settings.Wikipedia.PageName;
        var sectionName = Settings.Wikipedia.SectionName;

        var sectionsUrl = $"{apiUrl}?action=parse&page={pageName}&prop=sections&format=json";
        var sectionsJson = JsonDocument.Parse(await _httpClient.GetStringAsync(sectionsUrl));
        
        int? sectionIndex = null;
        foreach (var section in sectionsJson.RootElement.GetProperty("parse").GetProperty("sections").EnumerateArray())
        {
            if (section.GetProperty("line").GetString() == sectionName)
            {
                sectionIndex = int.Parse(section.GetProperty("index").GetString()!);
                break;
            }
        }

        if (!sectionIndex.HasValue) throw new Exception($"Section '{sectionName}' not found");

        var contentUrl = $"{apiUrl}?action=parse&page={pageName}&section={sectionIndex}&prop=text&format=json";
        var contentJson = JsonDocument.Parse(await _httpClient.GetStringAsync(contentUrl));
        var html = contentJson.RootElement.GetProperty("parse").GetProperty("text").GetProperty("*").GetString() ?? "";

        return CleanHtml(html);
    }

    private static string CleanHtml(string html)
    {
        html = ScriptStyleRegex().Replace(html, " ");
        html = RefSupRegex().Replace(html, "");
        html = RefListRegex().Replace(html, "");
        html = RefDivRegex().Replace(html, "");
        html = HttpUtility.HtmlDecode(html);
        html = HtmlTagsRegex().Replace(html, " ");
        html = EditLinksRegex().Replace(html, "");
        html = MwCssRegex().Replace(html, " ");
        html = CssBracesRegex().Replace(html, " ");
        html = WhitespaceRegex().Replace(html, " ");
        return html.Trim();
    }

    public void Dispose() => _httpClient.Dispose();
}
