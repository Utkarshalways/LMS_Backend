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
        Task<User?> GetUserByUsernameAsync(string username);
        Task<List<string>> GetUserRolesAsync(Guid userId);
        Task<UserWithRolesDto?> GetUserWithRolesAsync(Guid userId);
        Task<UserWithRolesDto?> GetUserWithRolesByUsernameAsync(string username);
        Task<bool> ConvertInstructorToStudentAsync(Guid userId);
        Task<string?> GoogleLoginAsync(string idToken);


    }
}