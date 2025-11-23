using ActorIAPI.Models;
using ActorIAPI.Models.DTOs;
using ActorIAPI.Providers;
using ActorIAPI.Repositories;

namespace ActorIAPI.Services
{
    public class ActorService : IActorService
    {
        private readonly IActorRepository _repository;
        private readonly IEnumerable<IProviderScraper> _scrapers;

        public ActorService(IActorRepository repository, IEnumerable<IProviderScraper> scrapers)
        {
            _repository = repository;
            _scrapers = scrapers;
        }

        public async Task<IEnumerable<ActorSummaryDto>> GetActorsAsync(ActorsQueryDto query)
        {
            // Validate pagination parameters
            if (query.Page < 1)
            {
                throw new ArgumentException("Page must be greater than 0", nameof(query.Page));
            }

            if (query.PageSize < 1 || query.PageSize > 100)
            {
                throw new ArgumentException("PageSize must be between 1 and 100", nameof(query.PageSize));
            }

            var actors = await _repository.GetFilteredAsync(query);
            return actors.Select(a => new ActorSummaryDto
            {
                Id = a.Id,
                Name = a.Name
            });
        }

        public async Task<Actor?> GetActorByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<ActorSummaryDto> CreateActorAsync(CreateActorDto dto)
        {
            // Validate rank uniqueness
            var rankExists = await _repository.RankExistsAsync(dto.Rank);
            if (rankExists)
            {
                throw new InvalidOperationException($"An actor with rank {dto.Rank} already exists.");
            }

            var actor = new Actor
            {
                Name = dto.Name,
                Rank = dto.Rank,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                Provider = dto.Provider
            };

            var createdActor = await _repository.AddAsync(actor);
            
            return new ActorSummaryDto
            {
                Id = createdActor.Id,
                Name = createdActor.Name
            };
        }

        public async Task<Actor?> UpdateActorAsync(int id, UpdateActorDto dto)
        {
            // Check if actor exists
            var existingActor = await _repository.GetByIdAsync(id);
            if (existingActor == null)
            {
                return null;
            }

            // Validate rank uniqueness (excluding current actor)
            if (dto.Rank != existingActor.Rank)
            {
                var rankExists = await _repository.RankExistsAsync(dto.Rank, id);
                if (rankExists)
                {
                    throw new InvalidOperationException($"An actor with rank {dto.Rank} already exists.");
                }
            }

            var actor = new Actor
            {
                Id = id,
                Name = dto.Name,
                Rank = dto.Rank,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                Provider = dto.Provider
            };

            return await _repository.UpdateAsync(id, actor);
        }

        public async Task<bool> DeleteActorAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Actor>> ScrapeAndAddActorsAsync(string provider, string url)
        {
            var scraper = _scrapers.FirstOrDefault(s => s.ProviderName.Equals(provider, StringComparison.OrdinalIgnoreCase));
            
            if (scraper == null)
            {
                throw new ArgumentException($"Provider '{provider}' is not supported.", nameof(provider));
            }

            var scrapedActors = await scraper.ScrapeActorsAsync(url);
            var addedActors = new List<Actor>();

            foreach (var actor in scrapedActors)
            {
                try
                {
                    // Check if rank already exists
                    var rankExists = await _repository.RankExistsAsync(actor.Rank);
                    if (!rankExists)
                    {
                        var createdActor = await _repository.AddAsync(actor);
                        addedActors.Add(createdActor);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error adding actor {actor.Name}: {ex.Message}");
                    continue;
                }
            }

            return addedActors;
        }
    }
}

