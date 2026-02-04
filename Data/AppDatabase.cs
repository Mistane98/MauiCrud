using CRUD.Models;
using SQLite;

namespace CRUD.Data;


public class AppDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public AppDatabase(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<Eleve>().Wait();
    }

    public Task<List<Eleve>> GetElevesAsync()
        => _database.Table<Eleve>().ToListAsync();

    public Task<int> SaveEleveAsync(Eleve eleve)
        => eleve.Id != 0
            ? _database.UpdateAsync(eleve)
            : _database.InsertAsync(eleve);

    public Task<int> DeleteEleveAsync(Eleve eleve)
        => _database.DeleteAsync(eleve);
}
