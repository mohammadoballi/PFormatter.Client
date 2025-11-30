using PFormatter.Client.Models;
using SQLite;
using Note = PFormatter.Client.Models.Note;
namespace PFormatter.App.Services;

public class NoteService
{
    private readonly SQLiteAsyncConnection _db;

    public NoteService()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "notes.db");
        _db = new SQLiteAsyncConnection(dbPath);
        _db.CreateTableAsync<Note>().Wait();
    }

    public Task<List<Note>> GetNotesAsync() =>
        _db.Table<Note>().OrderByDescending(n => n.UpdatedAt).ToListAsync();

    public Task<Note?> GetNoteAsync(int id) =>
        _db.Table<Note>().Where(n => n.Id == id).FirstOrDefaultAsync();

    public Task<int> SaveNoteAsync(Note note)
    {
        note.UpdatedAt = DateTime.Now;

        if (note.Id != 0)
            return _db.UpdateAsync(note);

        return _db.InsertAsync(note);
    }

    public Task<int> DeleteNoteAsync(Note note) =>
        _db.DeleteAsync(note);
}
