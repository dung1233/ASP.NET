using ASP.NET.Database.DTO.User;
using ASP.NET.Database.Model.User;
using ASP.NET.Database.Repositories.User;
using MongoDB.Bson;

namespace ASP.NET.Service
{
    public class UserAccountService : IUserAccountService
    {
        private readonly IUserAccountRepository _userAccountRepository;
        public UserAccountService(IUserAccountRepository userAccountRepository)
        {
            _userAccountRepository = userAccountRepository;
        }

        public async Task<bool> CreateUserAsync(CreateUserRequestDto dto)
        {
            var exist = await _userAccountRepository.GetByUserNameAsync(dto.UserName);
            if (exist != null) return false;

            var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new UserAccount
            {
                Id = ObjectId.GenerateNewId(),
                UserName = dto.UserName,
                PasswordHash = hash,
                Email = dto.Email,
                FullName = dto.FullName,
                CreatedAt = DateTime.UtcNow,
                RoleId = dto.RoleId
            };

            await _userAccountRepository.CreateAsync(user);
            return true;
        }
    }
}
