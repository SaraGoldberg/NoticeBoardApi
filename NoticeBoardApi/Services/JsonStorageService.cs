using Newtonsoft.Json;
using NoticeBoardApi.Services.Interfaces;
using System.Xml;

namespace NoticeBoardApi.Services
{
    public class JsonStorageService<T> : IJsonStorageService<T>
    {
        private readonly string _filePath;
        private readonly SemaphoreSlim _fileSemaphore = new(1, 1);

        public JsonStorageService(string fileName)
        {
            var dataFolder = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            _filePath = Path.Combine(dataFolder, fileName);
        }

        public async Task<List<T>> ReadAllAsync()
        {
            await _fileSemaphore.WaitAsync();
            try
            {
                if (!File.Exists(_filePath))
                {
                    await File.WriteAllTextAsync(_filePath, "[]");
                    return new List<T>();
                }

                var jsonContent = await File.ReadAllTextAsync(_filePath);
                var items = JsonConvert.DeserializeObject<List<T>>(jsonContent);
                return items ?? new List<T>();
            }
            finally
            {
                _fileSemaphore.Release();
            }
        }

        public async Task SaveAllAsync(List<T> items)
        {
            await _fileSemaphore.WaitAsync();
            try
            {
                var jsonContent = JsonConvert.SerializeObject(items, Newtonsoft.Json.Formatting.Indented);
                await File.WriteAllTextAsync(_filePath, jsonContent);
            }
            finally
            {
                _fileSemaphore.Release();
            }
        }

        public async Task<T?> GetByIdAsync(int id, Func<T, int> idSelector)
        {
            var items = await ReadAllAsync();
            return items.FirstOrDefault(item => idSelector(item) == id);
        }

        public async Task<T> AddAsync(T item, Func<T, int> idSelector, Action<T, int> idSetter)
        {
            var items = await ReadAllAsync();
            var maxId = items.Count > 0 ? items.Max(idSelector) : 0;
            idSetter(item, maxId + 1);

            items.Add(item);
            await SaveAllAsync(items);
            return item;
        }

        public async Task<bool> UpdateAsync(int id, T updatedItem, Func<T, int> idSelector)
        {
            var items = await ReadAllAsync();
            var existingIndex = items.FindIndex(item => idSelector(item) == id);

            if (existingIndex == -1) return false;

            items[existingIndex] = updatedItem;
            await SaveAllAsync(items);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, Func<T, int> idSelector)
        {
            var items = await ReadAllAsync();
            var itemToRemove = items.FirstOrDefault(item => idSelector(item) == id);

            if (itemToRemove == null) return false;

            items.Remove(itemToRemove);
            await SaveAllAsync(items);
            return true;
        }
    }
}
