using ASP.NET.Database.Model.User;
using ASP.NET.Database.Repositories.Permission;
using ASP.NET.Database.Repositories.Roles;



using MongoDB.Bson;

namespace ASP.NET.Service
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
    private readonly IPermissionService _permissionService;

    public RoleService(IRoleRepository roleRepository, IPermissionService permissionService)
    {
        _roleRepository = roleRepository;
        _permissionService = permissionService;
    }

    public async Task<bool> CreateAsync(Role role)
    {
        // Validation
        if (role == null || string.IsNullOrEmpty(role.Name))
            return false;

        // Chuẩn hóa tên role
        role.Name = role.Name.Trim();

        // Validate permissions nếu có
        if (role.Permissions != null && role.Permissions.Any())
        {
            var validPermissions = await _permissionService.ValidatePermissionsAsync(role.Permissions);
            if (!validPermissions)
                return false;
        }

        // Set default values
        role.CreatedAt = DateTime.UtcNow;
        role.IsActive = true;
        role.Permissions = role.Permissions ?? new List<string>();

        return await _roleRepository.CreateAsync(role);
    }

    public async Task<Role> GetByIdAsync(ObjectId id)
    {
        return await _roleRepository.GetByIdAsync(id);
    }

    public async Task<List<Role>> GetAllAsync()
    {
        return await _roleRepository.GetAllAsync();
    }

    public async Task<List<Role>> GetAllActiveAsync()
    {
        return await _roleRepository.GetAllActiveAsync();
    }

    public async Task<bool> ExistsAsync(ObjectId id)
    {
        return await _roleRepository.ExistsAsync(id);
    }

    public async Task<bool> UpdateAsync(Role role)
    {
        if (role == null || string.IsNullOrEmpty(role.Name))
            return false;

        // Validate permissions nếu có
        if (role.Permissions != null && role.Permissions.Any())
        {
            var validPermissions = await _permissionService.ValidatePermissionsAsync(role.Permissions);
            if (!validPermissions)
                return false;
        }

        return await _roleRepository.UpdateAsync(role);
    }

    public async Task<bool> DeleteAsync(ObjectId id)
    {
        // Kiểm tra role có tồn tại không
        var role = await GetByIdAsync(id);
        if (role == null) return false;

        // TODO: Kiểm tra role có đang được sử dụng bởi user nào không
        // var usersWithRole = await _userService.CountUsersByRoleAsync(id);
        // if (usersWithRole > 0) return false;

        return await _roleRepository.DeleteAsync(id);
    }

    public async Task<bool> ValidateRolePermissionsAsync(List<string> permissionCodes)
    {
        return await _permissionService.ValidatePermissionsAsync(permissionCodes);
    }
}
}