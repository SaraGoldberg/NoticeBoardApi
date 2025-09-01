namespace NoticeBoardApi.Services.Interfaces
{
    public interface IJsonStorageService<T>
    {
        Task<List<T>> ReadAllAsync();
        Task SaveAllAsync(List<T> items);
        Task<T?> GetByIdAsync(int id, Func<T, int> idSelector);
        Task<T> AddAsync(T item, Func<T, int> idSelector, Action<T, int> idSetter);
        Task<bool> UpdateAsync(int id, T updatedItem, Func<T, int> idSelector);
        Task<bool> DeleteAsync(int id, Func<T, int> idSelector);
    }
}