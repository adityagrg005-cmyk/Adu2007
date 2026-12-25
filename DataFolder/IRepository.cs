using GameLeaderboard.Models;

namespace GameLeaderboard.Data;

/// <summary>Repository pattern: the rest of the program does not know how data is stored.</summary>
public interface IRepository<T> where T : Entity
{
    /// <summary>All items, always in ID order (binary search relies on this).</summary>
    IReadOnlyList<T> GetAll();

    void Add(T item);
    void Load();
    void Save();
}