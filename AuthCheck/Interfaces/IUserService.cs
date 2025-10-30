using AuthCheck.Model;

namespace AuthCheck.Interfaces
{
    public interface IUserService
    {
        Task<bool> UpdateEmailAsync(UserUpdateEmailDto dto);
        Task<bool> UpdateUsernameAsync(UserUpdateUsernameDto dto);
        Task<bool> ChangePasswordAsync(UserChangePasswordDto dto);
    }
    
}
