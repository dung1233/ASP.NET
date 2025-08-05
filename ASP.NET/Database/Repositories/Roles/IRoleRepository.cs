using MongoDB.Bson;

namespace ASP.NET.Database.Repositories.Roles
{
    public interface IRoleRepository
    {
        Task<bool> CreateAsync(Model.User.Role role);
        Task<Model.User.Role> GetByIdAsync(ObjectId id);
        Task<Model.User.Role> GetByNameAsync(string name);
        Task<List<Model.User.Role>> GetAllAsync();
        Task<List<Model.User.Role>> GetAllActiveAsync();
        Task<bool> ExistsAsync(ObjectId id);
        Task<bool> UpdateAsync(Model.User.Role role);
        Task<bool> DeleteAsync(ObjectId id);
    }
}
