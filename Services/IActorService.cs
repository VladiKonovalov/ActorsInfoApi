using ActorIAPI.Models;
using ActorIAPI.Models.DTOs;

namespace ActorIAPI.Services
{
    public interface IActorService
    {
        Task<IEnumerable<ActorSummaryDto>> GetActorsAsync(ActorsQueryDto query);
        Task<Actor?> GetActorByIdAsync(int id);
        Task<ActorSummaryDto> CreateActorAsync(CreateActorDto dto);
        Task<Actor?> UpdateActorAsync(int id, UpdateActorDto dto);
        Task<bool> DeleteActorAsync(int id);
        Task<IEnumerable<Actor>> ScrapeAndAddActorsAsync(string provider, string url);
    }
}

