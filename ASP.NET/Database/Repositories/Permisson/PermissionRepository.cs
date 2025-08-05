using ASP.NET.Database.Model.User;
using MongoDB.Driver;

namespace ASP.NET.Database.Repositories.Permission
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly IMongoCollection<Model.User.Permission> _permissions;
        public PermissionRepository(IMongoDatabase database)
        {
            _permissions = database.GetCollection<Model.User.Permission>("Permissions");
        }

        public async Task<bool> CreateAsync(Model.User.Permission permission)
        {
            try
            {
                // Kiểm tra code đã tồn tại chưa
                var existing = await GetByCodeAsync(permission.Code);
                if (existing != null) return false;

                await _permissions.InsertOneAsync(permission);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<Model.User.Permission> GetByCodeAsync(string code)
        {
            return await _permissions.Find(p => p.Code == code).FirstOrDefaultAsync();
        }
        public async Task<List<Model.User.Permission>> GetAllAsync()
        {
            return await _permissions.Find(_ => true).ToListAsync();
        }
        public async Task<List<Model.User.Permission>> GetByCodesAsync(List<string> codes)
        {
            if (codes == null || !codes.Any()) return new List<Model.User.Permission>();

            return await _permissions.Find(p => codes.Contains(p.Code)).ToListAsync();
        }
        public async Task<bool> ExistsByCodeAsync(string code)
        {
            var count = await _permissions.CountDocumentsAsync(p => p.Code == code);
            return count > 0;
        }

        public async Task<bool> ValidateCodesAsync(List<string> codes)
        {
            if (codes == null || !codes.Any()) return true;

            var existingCount = await _permissions.CountDocumentsAsync(p => codes.Contains(p.Code));
            return existingCount == codes.Count;
        }

    }
}
