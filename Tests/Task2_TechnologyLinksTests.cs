using System.Linq;
using NUnit.Framework;
using WikipediaTests.Base;
using WikipediaTests.Pages;

namespace WikipediaTests.Tests;

[TestFixture]
public class Task2_TechnologyLinksTests : TestBase
{
    [Test]
    public void MicrosoftDevTools_AllTechnologyNames_ShouldBeLinks()
    {
        var page = new WikipediaArticlePage(Driver);
        page.NavigateTo(WikipediaUrl);

        var links = page.GetMicrosoftDevToolsLinks();
        Assert.That(links, Is.Not.Empty, "Should have links");

        var invalid = links
            .Where(l => string.IsNullOrEmpty(l.GetDomAttribute("href")) || 
                       (string.IsNullOrEmpty(l.Text.Trim()) && string.IsNullOrEmpty(l.GetDomAttribute("title"))))
            .Select(l => l.GetDomAttribute("href") ?? "no href")
            .ToList();

        TestContext.WriteLine($"Total: {links.Count}, Valid: {links.Count - invalid.Count}");
        Assert.That(invalid, Is.Empty, $"Invalid links: {string.Join(", ", invalid)}");
    }
}
