using ASP.NET.Database.DTO.Admin;

namespace ASP.NET.Service
{
    public interface IAdminAccountService
    {
        Task<AdminLoginResponseDto> LoginAsync(AdminLoginRequestDto loginDto);
        //Task<bool> CreateAccountAsync(AdminCreateRequestDto dto);
    }
}
