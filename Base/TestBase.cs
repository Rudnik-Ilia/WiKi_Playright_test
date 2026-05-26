using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WikipediaTests.Config;

namespace WikipediaTests.Base;

public class TestBase
{
    protected IWebDriver Driver { get; private set; } = null!;
    protected static TestSettings Settings => TestSettings.Instance;
    protected static string WikipediaUrl => Settings.Wikipedia.ArticleUrl;

    [SetUp]
    public void Setup()
    {
        var options = new ChromeOptions();
        if (Settings.Browser.StartMaximized)
            options.AddArgument("--start-maximized");
        
        Driver = new ChromeDriver(options);
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(Settings.Browser.ImplicitWaitSeconds);
    }

    [TearDown]
    public void TearDown()
    {
        Driver?.Quit();
        Driver?.Dispose();
    }
}
