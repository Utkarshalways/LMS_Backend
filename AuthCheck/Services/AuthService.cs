using AuthCheck.Data;
using AuthCheck.Entities;
using AuthCheck.Interfaces;
using AuthCheck.Model;
//using Microsoft.AspNetCore.Http.HttpResults;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Google.Apis.Auth;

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
            var user = new User
            {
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

            string token = CreateToken(user, roles);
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


        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<List<string>> GetUserRolesAsync(Guid userId)
        {
            return await context.UsersRoles
                .Where(ur => ur.UserId == userId)
                .Join(context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r.RoleName)
                .ToListAsync();
        }



        

public async Task<string?> GoogleLoginAsync(string idToken)
    {
        // Validate the Google token (audience: your client id)
        GoogleJsonWebSignature.Payload payload;
        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(
                idToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { configuration["AppSettings:GoogleClientId"] }
                });
        }
        catch
        {
            return null; // Invalid token
        }

        
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == payload.Email);
        if (user == null)
        {
            user = new User
            {
                Username = payload.Email.Split('@')[0],
                Email = payload.Email,
                PasswordHash = "", 
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            // Assign "student" role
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
        }

        // Get roles (like in normal login)
        var roles = await context.UsersRoles
            .Where(ur => ur.UserId == user.UserId)
            .Join(context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r.RoleName)
            .ToListAsync();

        if (!roles.Any())
            roles = new List<string> { "student" };

        string token = CreateToken(user, roles);
        return token;
    }


    public async Task<UserWithRolesDto?> GetUserWithRolesAsync(Guid userId)
        {
            // Fetch user and role info
            var user = await context.Users
                .Where(u => u.UserId == userId)
                .Select(u => new UserWithRolesDto
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    Email = u.Email,
                    Roles = context.UsersRoles
                        .Where(ur => ur.UserId == u.UserId)
                        .Join(context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r.RoleName)
                        .ToList()
                })
                .FirstOrDefaultAsync();

            return user;
        }

        public async Task<UserWithRolesDto?> GetUserWithRolesByUsernameAsync(string username)
        {
            var user = await context.Users
                .Where(u => u.Username == username)
                .Select(u => new UserWithRolesDto
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    Email = u.Email,
                    Roles = context.UsersRoles
                        .Where(ur => ur.UserId == u.UserId)
                        .Join(context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r.RoleName)
                        .ToList()
                })
                .FirstOrDefaultAsync();

            return user;
        }

        public async Task<bool> ConvertInstructorToStudentAsync(Guid userId)
        {
            
            var instructorRole = await context.Roles.FirstOrDefaultAsync(r => r.RoleName == "instructor");
            var studentRole = await context.Roles.FirstOrDefaultAsync(r => r.RoleName == "student");
            if (instructorRole == null || studentRole == null) return false;

            // Find and remove all instructor roles for this user
            var userInstructorRoles = await context.UsersRoles
                .Where(ur => ur.UserId == userId && ur.RoleId == instructorRole.RoleId)
                .ToListAsync();

            if (!userInstructorRoles.Any()) return false; // User is not instructor

            context.UsersRoles.RemoveRange(userInstructorRoles);

            // Add the student role if it doesn't exist
            var alreadyStudent = await context.UsersRoles
                .AnyAsync(ur => ur.UserId == userId && ur.RoleId == studentRole.RoleId);

            if (!alreadyStudent)
            {
                var studentUserRole = new UserRole
                {
                    UserId = userId,
                    RoleId = studentRole.RoleId
                };
                context.UsersRoles.Add(studentUserRole);
            }

            await context.SaveChangesAsync();
            return true;

        }


    }
}
