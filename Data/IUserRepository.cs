using BackendDevModule2.Models;

namespace BackendDevModule2.Data;

public enum UpdateResult { Updated, NotFound, Conflict }

/// <summary>
/// Storage abstraction for users. Endpoints depend on this, not on a concrete store,
/// so the in-memory implementation can be swapped for a database one without touching them.
/// </summary>
public interface IUserRepository
{
    IReadOnlyList<User> GetAll();
    User? GetById(int id);
    User Add(string name, string email);
    UpdateResult Update(User user);
    bool Delete(int id);
}
