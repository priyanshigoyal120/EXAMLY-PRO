using ExamlyPro.Contracts;
namespace ExamlyPro.Services;
// Generic class: the same repository can store any reference type.
public sealed class GenericRepository<T> : IRepository<T> where T : class
{
    private readonly List<T> _items;
    public GenericRepository(IEnumerable<T>? initial = null) => _items = initial?.ToList() ?? new();
    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();
    public void Add(T item) => _items.Add(item);
    public bool Remove(T item) => _items.Remove(item);
}