using ActorIAPI.Models;

namespace ActorIAPI.Providers
{
    public interface IProviderScraper
    {
        Task<IEnumerable<Actor>> ScrapeActorsAsync(string url);
        string ProviderName { get; }
    }
}

