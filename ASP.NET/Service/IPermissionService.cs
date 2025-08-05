using ASP.NET.Database.Model.User;
using ASP.NET.Database.Repositories.Permission;

namespace ASP.NET.Database.Repositories.Permission
{
    public interface IPermissionService
    {
        Task<bool> CreateAsync(Model.User.Permission permission);
        Task<List<Model.User.Permission>> GetAllAsync();
        Task<List<Model.User.Permission>> GetByCodesAsync(List<string> codes);
        Task<bool> ValidatePermissionsAsync(List<string> permissionCodes);
        Task<Model.User.Permission> GetByCodeAsync(string code);
    }
}
