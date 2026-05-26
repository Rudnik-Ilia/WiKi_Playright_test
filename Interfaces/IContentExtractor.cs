using System.Threading.Tasks;

namespace WikipediaTests.Interfaces;

public interface IContentExtractor
{
    Task<string> GetDebuggingFeaturesSectionAsync();
}
