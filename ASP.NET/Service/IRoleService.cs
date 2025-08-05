using ASP.NET.Database.Model.User;
using MongoDB.Bson;
using ASP.NET.Database.Repositories.Roles;

namespace ASP.NET.Service
{
    public interface IRoleService
    {
        Task<bool> CreateAsync(Role role);
        Task<Role> GetByIdAsync(ObjectId id);
        Task<List<Role>> GetAllAsync();
        Task<List<Role>> GetAllActiveAsync();
        Task<bool> ExistsAsync(ObjectId id);
        Task<bool> UpdateAsync(Role role);
        Task<bool> DeleteAsync(ObjectId id);
        Task<bool> ValidateRolePermissionsAsync(List<string> permissionCodes);
    }
}
