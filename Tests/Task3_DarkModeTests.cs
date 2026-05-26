using NUnit.Framework;
using WikipediaTests.Base;
using WikipediaTests.Pages;

namespace WikipediaTests.Tests;

[TestFixture]
public class Task3_DarkModeTests : TestBase
{
    [Test]
    public void ColorSettings_ChangeToDark_ShouldApplyDarkTheme()
    {
        var page = new WikipediaArticlePage(Driver);
        page.NavigateTo(WikipediaUrl);

        page.SetDarkMode();

        Assert.That(page.GetColorScheme(), Does.Contain("dark"), 
            $"Expected dark mode, got: {page.GetColorScheme()}");
    }
}
