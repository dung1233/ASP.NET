using ASP.NET.Database.Model.User;
using MongoDB.Driver;

namespace ASP.NET.Database.Repositories.User
{
    public class UserAccountRepository : IUserAccountRepository
    {
        private readonly IMongoCollection<UserAccount> _users;

        public UserAccountRepository(IMongoDatabase database)
        {
            _users = database.GetCollection<UserAccount>("Users"); 
        }

        public async Task CreateAsync(UserAccount user)
        {
            await _users.InsertOneAsync(user);
        }

        public async Task<UserAccount> GetByUserNameAsync(string username)
        {
            return await _users.Find(x => x.UserName == username).FirstOrDefaultAsync();
        }
    }
}
