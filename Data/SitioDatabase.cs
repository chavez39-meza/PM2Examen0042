using SQLite;
using PM2Examen0042.Models;

namespace PM2Examen0042.Data
{
    public class SitioDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public SitioDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Sitio>().Wait();
        }

        public Task<List<Sitio>> GetSitiosAsync()
        {
            return _database.Table<Sitio>().ToListAsync();
        }

        public Task<int> GuardarSitioAsync(Sitio sitio)
        {
            return _database.InsertAsync(sitio);
        }

        public Task<int> EliminarSitioAsync(Sitio sitio)
        {
            return _database.DeleteAsync(sitio);
        }
    }
}