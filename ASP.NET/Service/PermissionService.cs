using ASP.NET.Database.Model.User;
using ASP.NET.Database.Repositories.Permission;

namespace ASP.NET.Service
{
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _permissionRepository;

        public PermissionService(IPermissionRepository permissionRepository)
        {
            _permissionRepository = permissionRepository;
        }

        public async Task<bool> CreateAsync(Permission permission)
        {
            // Validation
            if (permission == null || string.IsNullOrEmpty(permission.Code) || string.IsNullOrEmpty(permission.Name))
                return false;

            // Chuẩn hóa code: uppercase và không có khoảng trắng
            permission.Code = permission.Code.Trim().ToUpper().Replace(" ", "_");

            // Kiểm tra định dạng code (chỉ chữ, số và dấu gạch dưới)
            if (!IsValidPermissionCode(permission.Code))
                return false;

            return await _permissionRepository.CreateAsync(permission);
        }

        public async Task<List<Permission>> GetAllAsync()
        {
            return await _permissionRepository.GetAllAsync();
        }

        public async Task<List<Permission>> GetByCodesAsync(List<string> codes)
        {
            if (codes == null || !codes.Any())
                return new List<Permission>();

            return await _permissionRepository.GetByCodesAsync(codes);
        }

        public async Task<bool> ValidatePermissionsAsync(List<string> permissionCodes)
        {
            if (permissionCodes == null || !permissionCodes.Any())
                return true;

            return await _permissionRepository.ValidateCodesAsync(permissionCodes);
        }

        public async Task<Permission> GetByCodeAsync(string code)
        {
            if (string.IsNullOrEmpty(code)) return null;

            return await _permissionRepository.GetByCodeAsync(code.ToUpper());
        }

        private bool IsValidPermissionCode(string code)
        {
            if (string.IsNullOrEmpty(code)) return false;

            // Chỉ cho phép chữ cái, số và dấu gạch dưới
            return code.All(c => char.IsLetterOrDigit(c) || c == '_');
        }
    }
}
