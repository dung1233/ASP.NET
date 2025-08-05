using ASP.NET.Database.Model.User;

namespace ASP.NET.Database.Repositories.Permission
{
    public interface IPermissionRepository
    {
        Task<bool> CreateAsync(Model.User.Permission permission);
        Task<Model.User.Permission> GetByCodeAsync(string code);
        Task<List<Model.User.Permission>> GetAllAsync();
        Task<List<Model.User.Permission>> GetByCodesAsync(List<string> codes);
        Task<bool> ExistsByCodeAsync(string code);
        Task<bool> ValidateCodesAsync(List<string> codes);
    }
}
