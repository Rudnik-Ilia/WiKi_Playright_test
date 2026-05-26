using System;
using System.Threading.Tasks;
using NUnit.Framework;
using WikipediaTests.Adapters;
using WikipediaTests.Api;
using WikipediaTests.Base;
using WikipediaTests.Interfaces;
using WikipediaTests.Pages;
using WikipediaTests.Utils;

namespace WikipediaTests.Tests;

[TestFixture]
public class Task1_DebuggingFeaturesTests : TestBase
{
    [Test]
    public async Task UniqueWordCount_UI_And_API_ShouldBeEqual()
    {
        var page = new WikipediaArticlePage(Driver);
        page.NavigateTo(WikipediaUrl);

        IContentExtractor uiExtractor = new UiContentExtractor(page);
        IContentExtractor apiExtractor = new WikipediaApiClient();

        var uiText = await uiExtractor.GetDebuggingFeaturesSectionAsync();
        var apiText = await apiExtractor.GetDebuggingFeaturesSectionAsync();
        
        var uiCount = TextNormalizer.CountUniqueWords(uiText);
        var apiCount = TextNormalizer.CountUniqueWords(apiText);

        TestContext.WriteLine($"UI: {uiCount} words, API: {apiCount} words");
        Assert.That(uiCount, Is.EqualTo(apiCount), $"Word counts differ. UI: {uiCount}, API: {apiCount}");

        (apiExtractor as IDisposable)?.Dispose();
    }
}
