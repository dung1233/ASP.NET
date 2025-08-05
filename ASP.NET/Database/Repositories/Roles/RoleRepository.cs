using ASP.NET.Database.Model.User;
using ASP.NET.Database.Repositories.Roles;
using MongoDB.Bson;
using MongoDB.Driver;

namespace ASP.NET.Database.Repositories.Roles
{
    public class RoleRepository : IRoleRepository
    {
        private readonly IMongoCollection<Model.User.Role> _roles;


        public RoleRepository(IMongoDatabase database)
        {
            _roles = database.GetCollection<Model.User.Role>("Roles");
        }

        public async Task<bool> CreateAsync(Model.User.Role role)
        {
            try
            {
                // Kiểm tra tên role đã tồn tại chưa
                var existing = await GetByNameAsync(role.Name);
                if (existing != null) return false;

                await _roles.InsertOneAsync(role);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Model.User.Role> GetByIdAsync(ObjectId id)
        {
            return await _roles.Find(r => r.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Model.User.Role> GetByNameAsync(string name)
        {
            return await _roles.Find(r => r.Name == name).FirstOrDefaultAsync();
        }

        public async Task<List<Model.User.Role>> GetAllAsync()
        {
            return await _roles.Find(_ => true).SortBy(r => r.Name).ToListAsync();
        }

        public async Task<List<Model.User.Role>> GetAllActiveAsync()
        {
            return await _roles.Find(r => r.IsActive == true).SortBy(r => r.Name).ToListAsync();
        }

        public async Task<bool> ExistsAsync(ObjectId id)
        {
            var count = await _roles.CountDocumentsAsync(r => r.Id == id && r.IsActive == true);
            return count > 0;
        }

        public async Task<bool> UpdateAsync(Model.User.Role role)
        {
            try
            {
                var result = await _roles.ReplaceOneAsync(r => r.Id == role.Id, role);
                return result.ModifiedCount > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(ObjectId id)
        {
            try
            {
                // Soft delete - chỉ set IsActive = false
                var update = Builders<Model.User.Role>.Update.Set(r => r.IsActive, false);
                var result = await _roles.UpdateOneAsync(r => r.Id == id, update);
                return result.ModifiedCount > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
