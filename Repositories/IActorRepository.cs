using ActorIAPI.Models;
using ActorIAPI.Models.DTOs;

namespace ActorIAPI.Repositories
{
    public interface IActorRepository
    {
        Task<IEnumerable<Actor>> GetAllAsync();
        Task<IEnumerable<Actor>> GetFilteredAsync(ActorsQueryDto query);
        Task<Actor?> GetByIdAsync(int id);
        Task<Actor?> GetByRankAsync(int rank);
        Task<Actor> AddAsync(Actor actor);
        Task<Actor?> UpdateAsync(int id, Actor actor);
        Task<bool> DeleteAsync(int id);
        Task<bool> RankExistsAsync(int rank, int? excludeId = null);
    }
}

