using ASP.NET.Database.DTO.Admin;
using ASP.NET.Database.Model.Admin;
using MongoDB.Bson;
using BCrypt.Net;
using ASP.NET.Database.Repositories.Admin;

namespace ASP.NET.Service
{
    public class AdminAccountService : IAdminAccountService
    {
        private readonly IAdminAccountRepository _adminAccountRepository;
        private readonly IJwtService _jwtService;

        public AdminAccountService(IAdminAccountRepository adminAccountRepository, IJwtService jwtService)
        {
            _adminAccountRepository = adminAccountRepository;
            _jwtService = jwtService;
        }

        public async Task<AdminLoginResponseDto> LoginAsync(AdminLoginRequestDto loginDto)
        {
            var admin = await _adminAccountRepository.GetByUsernameAsync(loginDto.Username);
            if (admin == null)
                return null;

            // Sử dụng BCrypt để verify password
            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, admin.PasswordHash))
                return null;

            // Tạo JWT token thực
            var token = _jwtService.GenerateToken(
                username: admin.Username,
                roleId: admin.RoleId,
                userId: admin.Id.ToString()
            );

            return new AdminLoginResponseDto
            {
                Username = admin.Username,
                RoleId = admin.RoleId,
                //UserId = admin.Id.ToString(),
                Token = token,
                //ExpiresAt = DateTime.UtcNow.AddMinutes(60) // 60 phút (có thể config)
            };
        }

        //public async Task<bool> CreateAccountAsync(AdminCreateRequestDto dto)
        //{
        //    var existing = await _adminAccountRepository.GetByUsernameAsync(dto.Username);
        //    if (existing != null) return false; // Tồn tại username rồi

        //    // Sử dụng BCrypt để hash password với workFactor = 12 (mặc định là 11)
        //    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password, 12);

        //    var newAdmin = new AdminAccount
        //    {
        //        Id = ObjectId.GenerateNewId(),
        //        Username = dto.Username,
        //        PasswordHash = hashedPassword,
        //        RoleId = dto.RoleId
        //    };

        //    await _adminAccountRepository.CreateAsync(newAdmin);
        //    return true;
        //}
    }
}