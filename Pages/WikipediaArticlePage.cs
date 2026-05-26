using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using WikipediaTests.Config;
using WikipediaTests.Utils;

namespace WikipediaTests.Pages;

public class WikipediaArticlePage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;
    private static TestSettings Settings => TestSettings.Instance;
    
    public WikipediaArticlePage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(Settings.Browser.ExplicitWaitSeconds));
    }

    public void NavigateTo(string url) => _driver.Navigate().GoToUrl(url);

    public string GetDebuggingFeaturesSectionText() =>
        ((IJavaScriptExecutor)_driver).ExecuteScript(JsScripts.GetSectionText)?.ToString() ?? "";

    public List<IWebElement> GetMicrosoftDevToolsLinks()
    {
        var navbox = _driver.FindElement(By.XPath(
            "//th[contains(@class,'navbox-title')]//a[contains(@title,'Microsoft development tools')]" +
            "/ancestor::table[contains(@class,'navbox')]"
        ));
        return navbox.FindElements(By.XPath(".//td[contains(@class,'navbox-list')]//li//a[@href]")).ToList();
    }

    public void SetDarkMode()
    {
        var darkInput = _wait.Until(d => d.FindElement(By.CssSelector("input[value='night']")));
        ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", darkInput);
        Thread.Sleep(Settings.Browser.DarkModeDelayMs);
    }

    public string GetColorScheme() => 
        _driver.FindElement(By.TagName("html")).GetCssValue("color-scheme");
}
