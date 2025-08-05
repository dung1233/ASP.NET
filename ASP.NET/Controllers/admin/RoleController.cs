using ASP.NET.Database.DTO.Permission;
using ASP.NET.Database.DTO.Role;
using ASP.NET.Database.Model.User;
using ASP.NET.Database.Repositories.Permission;
using ASP.NET.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using System.Security.Claims;

namespace ASP.NET.Database.Model.Admin
{
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;
        private readonly IPermissionService _permissionService;

        public RoleController(IRoleService roleService, IPermissionService permissionService)
        {
            _roleService = roleService;
            _permissionService = permissionService;
        }

        // Tạo Permission trước
        [HttpPost("permission")]
        public async Task<ActionResult> CreatePermission([FromBody] CreatePermissionDto dto)
        {
            if (!IsAdmin()) return Forbid("Chỉ admin mới có quyền tạo permission!");

            if (dto == null || string.IsNullOrEmpty(dto.Code) || string.IsNullOrEmpty(dto.Name))
                return BadRequest("Thiếu thông tin permission.");

            var permission = new Permission
            {
                Id = ObjectId.GenerateNewId(),
                Code = dto.Code.ToUpper(),
                Name = dto.Name,
                Description = dto.Description,
                Module = dto.Module,
                CreatedAt = DateTime.UtcNow
            };

            var success = await _permissionService.CreateAsync(permission);
            if (!success) return Conflict("Permission code đã tồn tại!");

            return Ok(new { message = "Tạo permission thành công!", code = permission.Code });
        }

        // Lấy danh sách Permission
        [HttpGet("permissions")]
        public async Task<ActionResult> GetPermissions()
        {
            if (!IsAdmin()) return Forbid();

            var permissions = await _permissionService.GetAllAsync();
            return Ok(permissions.Select(p => new PermissionDetailDto
            {
                Code = p.Code,
                Name = p.Name,
                Module = p.Module
            }));
        }

        // Tạo Role
        [HttpPost("role")]
        public async Task<ActionResult> CreateRole([FromBody] CreateRoleDto dto)
        {
            if (!IsAdmin()) return Forbid("Chỉ admin mới có quyền tạo role!");

            if (dto == null || string.IsNullOrEmpty(dto.Name))
                return BadRequest("Thiếu thông tin role.");

            // Kiểm tra permissions có tồn tại không
            if (dto.Permissions != null && dto.Permissions.Any())
            {
                var validPermissions = await _permissionService.ValidatePermissionsAsync(dto.Permissions);
                if (!validPermissions)
                    return BadRequest("Một số permission không tồn tại!");
            }

            var role = new Role
            {
                Id = ObjectId.GenerateNewId(),
                Name = dto.Name,
                Description = dto.Description,
                Permissions = dto.Permissions ?? new List<string>(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var success = await _roleService.CreateAsync(role);
            if (!success) return Conflict("Tên role đã tồn tại!");

            return Ok(new
            {
                message = "Tạo role thành công!",
                roleId = role.Id.ToString(),
                roleName = role.Name
            });
        }

        // Lấy danh sách Role (cho dropdown khi tạo user)
        [HttpGet("roles")]
        public async Task<ActionResult> GetRoles()
        {
            if (!IsAdmin()) return Forbid();

            var roles = await _roleService.GetAllActiveAsync();
            return Ok(roles.Select(r => new RoleSelectDto
            {
                Id = r.Id.ToString(),
                Name = r.Name,
                Description = r.Description
            }));
        }

        // Lấy chi tiết Role
        [HttpGet("role/{id}")]
        public async Task<ActionResult> GetRoleDetail(string id)
        {
            if (!IsAdmin()) return Forbid();

            if (!ObjectId.TryParse(id, out var objectId))
                return BadRequest("Invalid role ID");

            var role = await _roleService.GetByIdAsync(objectId);
            if (role == null) return NotFound("Role không tồn tại");

            var permissions = await _permissionService.GetByCodesAsync(role.Permissions);

            var result = new RoleDetailDto
            {
                Id = role.Id.ToString(),
                Name = role.Name,
                Description = role.Description,
                IsActive = role.IsActive,
                CreatedAt = role.CreatedAt,
                Permissions = permissions.Select(p => new PermissionDetailDto
                {
                    Code = p.Code,
                    Name = p.Name,
                    Module = p.Module
                }).ToList()
            };

            return Ok(result);
        }

        // Helper method kiểm tra admin
        private bool IsAdmin()
        {
            var roleId = User.FindFirst(ClaimTypes.Role)?.Value ?? User.FindFirst("roleId")?.Value;
            return roleId?.ToLower() == "admin";
        }

        //// Seed data mẫu
        //[HttpPost("seed-data")]
        //public async Task<ActionResult> SeedData()
        //{
        //    if (!IsAdmin()) return Forbid();

        //    // Tạo permissions mẫu
        //    var permissions = new[]
        //    {
        //        new Permission { Id = ObjectId.GenerateNewId(), Code = "VIEW_CUSTOMER", Name = "Xem khách hàng", Module = "Customer", CreatedAt = DateTime.UtcNow },
        //        new Permission { Id = ObjectId.GenerateNewId(), Code = "CREATE_CUSTOMER", Name = "Tạo khách hàng", Module = "Customer", CreatedAt = DateTime.UtcNow },
        //        new Permission { Id = ObjectId.GenerateNewId(), Code = "UPDATE_CUSTOMER", Name = "Sửa khách hàng", Module = "Customer", CreatedAt = DateTime.UtcNow },
        //        new Permission { Id = ObjectId.GenerateNewId(), Code = "DELETE_CUSTOMER", Name = "Xóa khách hàng", Module = "Customer", CreatedAt = DateTime.UtcNow },
        //        new Permission { Id = ObjectId.GenerateNewId(), Code = "VIEW_ORDER", Name = "Xem đơn hàng", Module = "Order", CreatedAt = DateTime.UtcNow },
        //        new Permission { Id = ObjectId.GenerateNewId(), Code = "CREATE_ORDER", Name = "Tạo đơn hàng", Module = "Order", CreatedAt = DateTime.UtcNow },
        //        new Permission { Id = ObjectId.GenerateNewId(), Code = "VIEW_REPORT", Name = "Xem báo cáo", Module = "Report", CreatedAt = DateTime.UtcNow }
        //    };

        //    foreach (var permission in permissions)
        //    {
        //        await _permissionService.CreateAsync(permission);
        //    }

        //    // Tạo roles mẫu
        //    var roles = new[]
        //    {
        //        new Role
        //        {
        //            Id = ObjectId.GenerateNewId(),
        //            Name = "Nhân viên bán hàng",
        //            Description = "Chăm sóc khách hàng và tạo đơn hàng",
        //            Permissions = new List<string> { "VIEW_CUSTOMER", "CREATE_CUSTOMER", "UPDATE_CUSTOMER", "VIEW_ORDER", "CREATE_ORDER" },
        //            CreatedAt = DateTime.UtcNow,
        //            IsActive = true
        //        },
        //        new Role
        //        {
        //            Id = ObjectId.GenerateNewId(),
        //            Name = "Nhân viên chăm sóc",
        //            Description = "Chỉ xem và cập nhật thông tin khách hàng",
        //            Permissions = new List<string> { "VIEW_CUSTOMER", "UPDATE_CUSTOMER" },
        //            CreatedAt = DateTime.UtcNow,
        //            IsActive = true
        //        },
        //        new Role
        //        {
        //            Id = ObjectId.GenerateNewId(),
        //            Name = "Quản lý",
        //            Description = "Xem tất cả thông tin và báo cáo",
        //            Permissions = new List<string> { "VIEW_CUSTOMER", "CREATE_CUSTOMER", "UPDATE_CUSTOMER", "VIEW_ORDER", "CREATE_ORDER", "VIEW_REPORT" },
        //            CreatedAt = DateTime.UtcNow,
        //            IsActive = true
        //        }
        //    };

        //    foreach (var role in roles)
        //    {
        //        await _roleService.CreateAsync(role);
        //    }

        //    return Ok(new { message = "Seed data thành công!" });
        //}
    }
}
