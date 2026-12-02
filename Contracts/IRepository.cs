namespace ExamlyPro.Contracts;
public interface IRepository<T> where T : class
{
    IReadOnlyList<T> GetAll();
    void Add(T item);
    bool Remove(T item);
}