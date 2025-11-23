using ActorIAPI.Models;
using System.Collections.Concurrent;

namespace ActorIAPI.Data
{
    public interface IInMemoryDb
    {
        ConcurrentDictionary<int, Actor> Actors { get; }
        int GetNextId();
    }

    public class InMemoryDb : IInMemoryDb
    {
        private readonly ConcurrentDictionary<int, Actor> _actors = new();
        private int _nextId = 1;
        private readonly object _lockObject = new();

        public ConcurrentDictionary<int, Actor> Actors => _actors;

        public int GetNextId()
        {
            lock (_lockObject)
            {
                return _nextId++;
            }
        }
    }
}

