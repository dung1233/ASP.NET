using ASP.NET.Database.DTO.Admin;
using ASP.NET.Database.DTO.User;
using ASP.NET.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using System.Security.Claims;

namespace ASP.NET.Controllers.admin
{
    [ApiController]
    [Route("api/admin/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminAccountService _adminAccountService;
        private readonly IUserAccountService _userAccountService;
        private readonly IRoleService _roleService;

        public AdminController(
            IAdminAccountService adminAccountService,
            IUserAccountService userAccountService,
            IRoleService roleService)
        {
            _adminAccountService = adminAccountService;
            _userAccountService = userAccountService;
            _roleService = roleService;
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] AdminLoginRequestDto loginDto)
        {
            if (loginDto == null || string.IsNullOrEmpty(loginDto.Username) || string.IsNullOrEmpty(loginDto.Password))
            {
                return BadRequest("Invalid login request");
            }

            var response = await _adminAccountService.LoginAsync(loginDto);
            if (response == null)
            {
                return Unauthorized("Invalid username or password");
            }

            return Ok(response);
        }

        [HttpPost("create-user")]
        [Authorize]
        public async Task<ActionResult> CreateUser([FromBody] CreateUserRequestDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.UserName) || string.IsNullOrEmpty(dto.Password))
                return BadRequest("Thiếu thông tin.");

            // Kiểm tra quyền admin
            var roleId = User.FindFirst(ClaimTypes.Role)?.Value ?? User.FindFirst("roleId")?.Value;
            if (string.IsNullOrEmpty(roleId) || roleId.ToLower() != "admin")
            {
                return Forbid("Bạn không có quyền tạo tài khoản user!");
            }

            // Validate roleId có tồn tại không
            if (!string.IsNullOrEmpty(dto.RoleId))
            {
                if (!ObjectId.TryParse(dto.RoleId, out var roleObjectId))
                    return BadRequest("RoleId không đúng định dạng.");

                var roleExists = await _roleService.ExistsAsync(roleObjectId);
                if (!roleExists)
                    return BadRequest("Role không tồn tại hoặc đã bị vô hiệu hóa!");
            }

            var ok = await _userAccountService.CreateUserAsync(dto);
            if (!ok) return Conflict("Tên đăng nhập đã tồn tại!");

            var adminUsername = User.FindFirst(ClaimTypes.Name)?.Value ?? User.FindFirst("username")?.Value;

            return Ok(new
            {
                message = "Tạo tài khoản user thành công!",
                createdBy = adminUsername,
                userName = dto.UserName
            });
        }

        // API để lấy danh sách roles cho dropdown
        [HttpGet("available-roles")]
        [Authorize]
        public async Task<ActionResult> GetAvailableRoles()
        {
            var roleId = User.FindFirst(ClaimTypes.Role)?.Value ?? User.FindFirst("roleId")?.Value;
            if (roleId?.ToLower() != "admin") return Forbid();

            var roles = await _roleService.GetAllActiveAsync();
            return Ok(roles.Select(r => new {
                a = r.Id.ToString(), // id
                b = r.Name,          // name
                c = r.Description    // description
            }));
        }

        // API test JWT token
        [HttpGet("profile")]
        [Authorize]
        public IActionResult GetProfile()
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? User.FindFirst("username")?.Value;
            var roleId = User.FindFirst(ClaimTypes.Role)?.Value ?? User.FindFirst("roleId")?.Value;
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("userId")?.Value;

            return Ok(new
            {
                a = username,  // username
                b = roleId,    // roleId
                c = userId,    // userId
                d = "Admin profile info" // message
            });
        }
    }
}