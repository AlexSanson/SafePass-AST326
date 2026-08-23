using SafePass.Models;
using SQLite;

namespace SafePass.Data
{
    public static class AccountDatabase
    {
        private static SQLiteAsyncConnection? database;

        private static async Task InitializeAsync()
        {
            if (database is not null)
                return;

            string databasePath = Path.Combine(FileSystem.AppDataDirectory, "safepass.db3");
            database = new SQLiteAsyncConnection(databasePath);
            await database.CreateTableAsync<AccountItems>();
        }

        public static async Task<List<AccountItems>> GetAccountsAsync()
        {
            await InitializeAsync();
            return await database!.Table<AccountItems>().ToListAsync();
        }

        public static async Task<int> SaveAccountAsync(AccountItems account)
        {
            await InitializeAsync();
            return await database!.InsertAsync(account);
        }
    }
}
