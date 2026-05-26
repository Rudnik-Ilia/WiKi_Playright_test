using System.Threading.Tasks;
using WikipediaTests.Interfaces;
using WikipediaTests.Pages;

namespace WikipediaTests.Adapters;

public class UiContentExtractor : IContentExtractor
{
    private readonly WikipediaArticlePage _page;

    public UiContentExtractor(WikipediaArticlePage page) => _page = page;

    public Task<string> GetDebuggingFeaturesSectionAsync() => 
        Task.FromResult(_page.GetDebuggingFeaturesSectionText());
}
