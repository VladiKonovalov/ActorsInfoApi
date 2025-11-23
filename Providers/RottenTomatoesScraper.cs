using ActorIAPI.Models;
using HtmlAgilityPack;

namespace ActorIAPI.Providers
{
    public class RottenTomatoesScraper : IProviderScraper
    {
        public string ProviderName => "Rotten Tomatoes";

        public async Task<IEnumerable<Actor>> ScrapeActorsAsync(string url)
        {
            var actors = new List<Actor>();
            var web = new HtmlWeb();
            
            try
            {
                var doc = await web.LoadFromWebAsync(url);
                
                // Rotten Tomatoes structure will vary - this is a placeholder implementation
                // Adjust XPath selectors based on actual Rotten Tomatoes HTML structure
                var actorNodes = doc.DocumentNode.SelectNodes("//div[contains(@class, 'actor')] | //article[contains(@class, 'cast-item')]");
                
                if (actorNodes != null)
                {
                    int rank = 1;
                    foreach (var node in actorNodes)
                    {
                        try
                        {
                            var nameNode = node.SelectSingleNode(".//h3 | .//h2 | .//a[contains(@class, 'name')]");
                            var name = nameNode?.InnerText?.Trim() ?? string.Empty;
                            
                            if (string.IsNullOrEmpty(name))
                                continue;

                            var descriptionNode = node.SelectSingleNode(".//p | .//div[contains(@class, 'description')]");
                            var description = descriptionNode?.InnerText?.Trim() ?? string.Empty;
                            
                            var imageNode = node.SelectSingleNode(".//img");
                            var imageUrl = imageNode?.GetAttributeValue("src", string.Empty) ?? string.Empty;

                            var actor = new Actor
                            {
                                Name = name,
                                Rank = rank,
                                Description = description,
                                ImageUrl = imageUrl,
                                Provider = ProviderName
                            };

                            actors.Add(actor);
                            rank++;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error parsing Rotten Tomatoes actor node: {ex.Message}");
                            continue;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error scraping Rotten Tomatoes: {ex.Message}");
                throw;
            }

            return actors;
        }
    }
}

