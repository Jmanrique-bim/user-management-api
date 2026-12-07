using System.Collections.Concurrent;
using BackendDevModule2.Models;

namespace BackendDevModule2.Data;

/// <summary>Thread-safe in-memory store. Registered as a singleton; data is lost on restart.</summary>
public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private int _nextId;

    public IReadOnlyList<User> GetAll() => _users.Values.OrderBy(u => u.Id).ToList();

    public User? GetById(int id) => _users.GetValueOrDefault(id);

    public User Add(string name, string email)
    {
        var user = new User(Interlocked.Increment(ref _nextId), name, email);
        _users[user.Id] = user;
        return user;
    }

    public UpdateResult Update(User user)
    {
        if (!_users.TryGetValue(user.Id, out var current)) return UpdateResult.NotFound;

        // Atomic compare-and-swap: only writes if the stored user is still the one we read.
        // A concurrent update or delete in between makes this fail instead of overwriting/resurrecting.
        return _users.TryUpdate(user.Id, user, current) ? UpdateResult.Updated : UpdateResult.Conflict;
    }

    public bool Delete(int id) => _users.TryRemove(id, out _);
}
