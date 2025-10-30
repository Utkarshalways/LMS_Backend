using AuthCheck.Data;
using AuthCheck.Entities;
using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.AspNetCore.Identity;

namespace AuthCheck.Services
{
    public class UserService : IUserService
    {
        private readonly MyDbContext _context;
        public UserService(MyDbContext context) => _context = context;

        public async Task<bool> UpdateEmailAsync(UserUpdateEmailDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null) return false;
            user.Email = dto.NewEmail;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateUsernameAsync(UserUpdateUsernameDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null) return false;
            user.Username = dto.NewUsername;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ChangePasswordAsync(UserChangePasswordDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null) return false;

            // Check old password using BCrypt
            if (!string.IsNullOrEmpty(dto.OldPassword))
            {
                bool verified = BCrypt.Net.BCrypt.Verify(dto.OldPassword, user.PasswordHash);
                if (!verified) return false; 
            }

            
            string newHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            if(newHash == dto.OldPassword)
            {
                return false;
            }
            user.PasswordHash = newHash;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
