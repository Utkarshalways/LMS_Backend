using AuthCheck.Entities;
using AuthCheck.Model;

namespace AuthCheck.Interfaces
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(UserDto userDto);
        Task<User?> RegisterAsync(UserDto userDto);
        Task<UsersListDto[]?> GetAllUsers();
        Task<bool> MakeUserInstructorAsync(Guid userId);
    }
}