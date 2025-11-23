using ActorIAPI.Data;
using ActorIAPI.Models;
using ActorIAPI.Models.DTOs;

namespace ActorIAPI.Repositories
{
    public class ActorRepository : IActorRepository
    {
        private readonly IInMemoryDb _db;

        public ActorRepository(IInMemoryDb db)
        {
            _db = db;
        }

        public Task<IEnumerable<Actor>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Actor>>(_db.Actors.Values.OrderBy(a => a.Rank).ToList());
        }

        public Task<IEnumerable<Actor>> GetFilteredAsync(ActorsQueryDto query)
        {
            var actors = _db.Actors.Values.AsEnumerable();

            // Filter by name (partial match, case-insensitive)
            if (!string.IsNullOrWhiteSpace(query.Name))
            {
                actors = actors.Where(a => a.Name.Contains(query.Name, StringComparison.OrdinalIgnoreCase));
            }

            // Filter by rank range
            if (query.RankMin.HasValue)
            {
                actors = actors.Where(a => a.Rank >= query.RankMin.Value);
            }

            if (query.RankMax.HasValue)
            {
                actors = actors.Where(a => a.Rank <= query.RankMax.Value);
            }

            // Order by rank
            actors = actors.OrderBy(a => a.Rank);

            // Apply pagination
            var skip = (query.Page - 1) * query.PageSize;
            actors = actors.Skip(skip).Take(query.PageSize);

            return Task.FromResult(actors);
        }

        public Task<Actor?> GetByIdAsync(int id)
        {
            _db.Actors.TryGetValue(id, out var actor);
            return Task.FromResult(actor);
        }

        public Task<Actor?> GetByRankAsync(int rank)
        {
            var actor = _db.Actors.Values.FirstOrDefault(a => a.Rank == rank);
            return Task.FromResult(actor);
        }

        public Task<Actor> AddAsync(Actor actor)
        {
            actor.Id = _db.GetNextId();
            _db.Actors.TryAdd(actor.Id, actor);
            return Task.FromResult(actor);
        }

        public Task<Actor?> UpdateAsync(int id, Actor actor)
        {
            if (!_db.Actors.ContainsKey(id))
            {
                return Task.FromResult<Actor?>(null);
            }

            actor.Id = id;
            _db.Actors[id] = actor;
            return Task.FromResult<Actor?>(actor);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return Task.FromResult(_db.Actors.TryRemove(id, out _));
        }

        public Task<bool> RankExistsAsync(int rank, int? excludeId = null)
        {
            var exists = _db.Actors.Values.Any(a => a.Rank == rank && (!excludeId.HasValue || a.Id != excludeId.Value));
            return Task.FromResult(exists);
        }
    }
}

