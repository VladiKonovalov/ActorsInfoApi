using ActorIAPI.Models;
using HtmlAgilityPack;

namespace ActorIAPI.Providers
{
    public class IMDbScraper : IProviderScraper
    {
        public string ProviderName => "IMDb";

        public async Task<IEnumerable<Actor>> ScrapeActorsAsync(string url)
        {
            var actors = new List<Actor>();
            var web = new HtmlWeb();
            
            // Set User-Agent to avoid blocking
            web.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36";
            
            try
            {
                var doc = await web.LoadFromWebAsync(url);
                
                if (doc == null || doc.DocumentNode == null)
                {
                    Console.WriteLine("Warning: Could not load IMDb page - document is null");
                    return actors;
                }
                
                // Try multiple XPath selectors for flexibility
                var actorNodes = doc.DocumentNode.SelectNodes("//div[contains(@class, 'lister-item-content')]") 
                    ?? doc.DocumentNode.SelectNodes("//div[contains(@class, 'lister-item')]//div[contains(@class, 'content')]")
                    ?? doc.DocumentNode.SelectNodes("//div[@class='lister-item-content']");
                
                if (actorNodes != null && actorNodes.Count > 0)
                {
                    Console.WriteLine($"Found {actorNodes.Count} actor nodes on IMDb page");
                    int rank = 1;
                    foreach (var node in actorNodes)
                    {
                        try
                        {
                            // Try multiple selectors for actor name
                            var nameNode = node.SelectSingleNode(".//h3/a") 
                                ?? node.SelectSingleNode(".//h3//a")
                                ?? node.SelectSingleNode(".//a[contains(@href, '/name/')]");
                            var name = nameNode?.InnerText?.Trim() ?? string.Empty;
                            
                            if (string.IsNullOrEmpty(name))
                            {
                                Console.WriteLine($"Warning: Could not find actor name in node");
                                continue;
                            }

                            // Try multiple selectors for description
                            var descriptionNode = node.SelectSingleNode(".//p[contains(@class, 'text-muted')]")
                                ?? node.SelectSingleNode(".//p[@class='text-muted']")
                                ?? node.SelectSingleNode(".//p[contains(@class, 'description')]");
                            var description = descriptionNode?.InnerText?.Trim() ?? string.Empty;
                            
                            // Try to get image
                            var imageNode = node.SelectSingleNode(".//img")
                                ?? node.SelectSingleNode(".//div[contains(@class, 'lister-item-image')]//img")
                                ?? node.SelectSingleNode("ancestor::div[contains(@class, 'lister-item')]//img");
                            var imageUrl = imageNode?.GetAttributeValue("src", string.Empty) ?? string.Empty;
                            
                            // Try to get rank from the list
                            var rankNode = node.SelectSingleNode(".//span[contains(@class, 'lister-item-index')]")
                                ?? node.SelectSingleNode(".//span[@class='lister-item-index']")
                                ?? node.SelectSingleNode("ancestor::div[contains(@class, 'lister-item')]//span[contains(@class, 'lister-item-index')]");
                            
                            if (rankNode != null)
                            {
                                var rankText = rankNode.InnerText?.Replace(".", "").Replace(",", "").Trim();
                                if (int.TryParse(rankText, out var parsedRank))
                                {
                                    rank = parsedRank;
                                }
                            }

                            var actor = new Actor
                            {
                                Name = name,
                                Rank = rank,
                                Description = description,
                                ImageUrl = imageUrl,
                                Provider = ProviderName
                            };

                            actors.Add(actor);
                            Console.WriteLine($"Parsed actor: {name} (Rank: {rank})");
                            rank++;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error parsing actor node: {ex.Message}");
                            continue;
                        }
                    }
                    
                    Console.WriteLine($"Successfully parsed {actors.Count} actors from IMDb");
                }
                else
                {
                    Console.WriteLine("Warning: No actor nodes found on IMDb page. The page structure may have changed.");
                    Console.WriteLine("Page title: " + (doc.DocumentNode.SelectSingleNode("//title")?.InnerText ?? "Unknown"));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error scraping IMDb: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                // Don't throw - return empty list so tests can continue with manual data
                return actors;
            }

            return actors;
        }
    }
}

