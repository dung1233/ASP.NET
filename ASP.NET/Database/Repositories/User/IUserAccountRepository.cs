using ASP.NET.Database.Model.User;

namespace ASP.NET.Database.Repositories.User
{
    public interface IUserAccountRepository
    {
        Task<UserAccount> GetByUserNameAsync(string username);
        Task CreateAsync(UserAccount user);
    }
}
