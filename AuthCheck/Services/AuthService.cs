using AuthCheck.Data;
using AuthCheck.Entities;
using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthCheck.Services
{
    public class AuthService : IAuthService
    {

        private readonly IConfiguration configuration;
        private readonly MyDbContext context;
        public AuthService(IConfiguration configuration, MyDbContext context)
        {
            this.configuration = configuration;
            this.context = context;
        }

        public async Task<User?> RegisterAsync(UserDto userDto)
        {
            if (await context.Users.AnyAsync(u => u.Username == userDto.Username))
            {
                return null;
            }
            var user = new User {
                Username = userDto.Username,
                Email = userDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.Password),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();


            var studentRole = await context.Roles.FirstOrDefaultAsync(r => r.RoleName == "student");
            if (studentRole != null)
            {
                context.UsersRoles.Add(new UserRole
                {
                    UserId = user.UserId,
                    RoleId = studentRole.RoleId
                });
                await context.SaveChangesAsync();
            }
            else
            {
                
                Console.WriteLine("Warning: 'student' role not found during registration.");
                
            }


            return user;
        }

        public async Task<string?> LoginAsync(UserDto userDto)
        {

            User? user = await context.Users.FirstOrDefaultAsync(u => u.Username == userDto.Username);
                if (user is null)
            {
                return null;
            }

            if (!BCrypt.Net.BCrypt.Verify(userDto.Password, user.PasswordHash))
            {
                return null;

            }


            var roles = await context.UsersRoles
         .Where(ur => ur.UserId == user.UserId)
         .Join(context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r.RoleName)
         .ToListAsync();

            if (!roles.Any())
            {
                // You can auto-assign "student" here if needed, but better in registration
                roles = new List<string> { "student" };
            }

            string token = CreateToken(user,roles);
            return token;

        }

        private string CreateToken(User user, List<string> roles)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenKey = configuration.GetSection("AppSettings:Token").Value;
            if (string.IsNullOrEmpty(tokenKey))
            {
                throw new Exception("JWT Token key not found in configuration");
            }


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration.GetSection("AppSettings:Issuer").Value,
                audience: configuration.GetSection("AppSettings:Audience").Value,
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds);


            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return jwt;
        }

       public async Task<UsersListDto[]> GetAllUsers()
        {
             var users = await context.Users
        .Select(u => new UsersListDto { UserId = u.UserId, Username = u.Username, Email = u.Email })
        .ToArrayAsync();

            return users;
        }




        public async Task<bool> MakeUserInstructorAsync(Guid userId)
        {

            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return false; // Or throw an exception if preferred
            }

            // Get the instructor role
            var instructorRole = await context.Roles.FirstOrDefaultAsync(r => r.RoleName == "instructor");
            if (instructorRole == null)
            {
                return false;
            }


            var alreadyInstructor = await context.UsersRoles
                .AnyAsync(ur => ur.UserId == userId && ur.RoleId == instructorRole.RoleId);
            if (alreadyInstructor)
            {
                return false;
            }

            context.UsersRoles.Add(new UserRole
            {
                UserId = userId,
                RoleId = instructorRole.RoleId
            });

            await context.SaveChangesAsync();
            return true;
        }




    }


}
