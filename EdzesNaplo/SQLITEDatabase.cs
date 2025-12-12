using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdzesNaplo
{
    public class SQLITEDatabase
    {

        SQLite.SQLiteOpenFlags Flags =
        SQLite.SQLiteOpenFlags.ReadWrite |
        SQLite.SQLiteOpenFlags.Create |
        SQLite.SQLiteOpenFlags.SharedCache;

        string databasePath =
        Path.Combine(FileSystem.Current.AppDataDirectory, "edzes.db3");

        SQLiteAsyncConnection database;
        bool isInitialized = false;

        public SQLITEDatabase()
        {
            database = new SQLiteAsyncConnection(databasePath, Flags);
            database.CreateTableAsync<Edzes>().Wait();
        }

        public async Task<List<Edzes>> GetEdzesAsync()
        {
            return await database.Table<Edzes>().ToListAsync();
        }

        public async Task<Edzes> GetEdzesAsync(int id)
        {
            return await database.Table<Edzes>().Where(i => i.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateEdzesAsync(Edzes edzes)
        {
            await database.InsertAsync(edzes);
        }

        public async Task UpdateEdzesAsync(Edzes edzes)
        {
            await database.UpdateAsync(edzes);
        }

        public async Task DeleteEdzesAsync(Edzes edzes)
        {
            await database.DeleteAsync(edzes);

        }
    }
}
