using ASP.NET.Database.DTO.User;

namespace ASP.NET.Service
{
    public interface IUserAccountService
    {
        Task<bool> CreateUserAsync(CreateUserRequestDto dto);
        //Task<UserAccount?> GetByUserNameAsync(string userName);

    }
}
