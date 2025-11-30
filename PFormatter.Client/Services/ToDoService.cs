using PFormatter.Client.Models;
using SQLite;

namespace PFormatter.Client.Services
{
    public class ToDoService
    {
        private readonly SQLiteAsyncConnection _db;

        public ToDoService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "todos.db");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<ToDoItem>().Wait();
        }

        public Task<List<ToDoItem>> GetAllAsync() =>
            _db.Table<ToDoItem>().OrderByDescending(t => t.Priority).ThenBy(t => t.DueDate).ToListAsync();

        public Task<List<ToDoItem>> GetPendingAsync() =>
            _db.Table<ToDoItem>().Where(t => !t.IsCompleted).OrderByDescending(t => t.Priority).ToListAsync();

        public Task<List<ToDoItem>> GetCompletedAsync() =>
            _db.Table<ToDoItem>().Where(t => t.IsCompleted).OrderByDescending(t => t.CreatedAt).ToListAsync();

        public Task<ToDoItem?> GetByIdAsync(int id) =>
            _db.Table<ToDoItem>().Where(t => t.Id == id).FirstOrDefaultAsync();

        public Task<int> SaveAsync(ToDoItem item)
        {
            if (item.Id != 0)
                return _db.UpdateAsync(item);

            item.CreatedAt = DateTime.Now;
            return _db.InsertAsync(item);
        }

        public Task<int> DeleteAsync(ToDoItem item) =>
            _db.DeleteAsync(item);

        public async Task ToggleCompleteAsync(ToDoItem item)
        {
            item.IsCompleted = !item.IsCompleted;
            await _db.UpdateAsync(item);
        }
    }
}
