using ASP.NET.Database.Model.Admin;

namespace ASP.NET.Database.Repositories.Admin
{
    public interface IAdminAccountRepository
    {
        Task<AdminAccount> GetByUsernameAsync(string username);
        Task CreateAsync(AdminAccount account);
    }
}
