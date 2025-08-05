using ASP.NET.Database.Model.Admin;
using MongoDB.Driver;

namespace ASP.NET.Database.Repositories.Admin
{
    public class AdminAccountRepository : IAdminAccountRepository
    {
        private readonly IMongoCollection<AdminAccount> _adminAccounts;
    

        public AdminAccountRepository(IMongoDatabase database)
        {
            _adminAccounts = database.GetCollection<AdminAccount>("AdminAccounts");
        }
        public async Task<AdminAccount> GetByUsernameAsync(string username)
        {
            return await _adminAccounts.Find(a => a.Username == username).FirstOrDefaultAsync();
        }
        public async Task CreateAsync(AdminAccount account)
        {
            await _adminAccounts.InsertOneAsync(account);
        }

    }
}