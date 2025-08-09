using Microsoft.EntityFrameworkCore;
using ProductCategoryMvcCore.Models;
using System.Security.Cryptography;
using System.Text;

namespace ProductCategoryMvcCore.Services
{
    public class UserService: IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserById(string userId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<bool> CreateUser(string email, string password, List<string>? roles = null)
        {
            if (await GetUserByEmail(email) != null)
            {
                return false; 
            }

            CreatePasswordHash(password, out byte[] passwordHash, out byte[] passwordSalt);

            var user = new User
            {
                Email = email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Roles = roles ?? new List<string>()
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(); 
            return true;
        }

        public async Task<bool> ValidateUser(string email, string password)
        {
            var user = await GetUserByEmail(email);
            if (user == null)
            {
                return false; 
            }
            return VerifyPasswordHash(password, user.PasswordHash, user.PasswordSalt);
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<bool> UpdateUserRoles(string userId, List<string> newRoles)
        {
            var user = await GetUserById(userId);
            if (user == null)
            {
                return false;
            }
            user.Roles = newRoles; 
            _context.Users.Update(user);
            await _context.SaveChangesAsync(); 
            return true;
        }

        
        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        private bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            using (var hmac = new HMACSHA512(storedSalt))
            {
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                return computedHash.SequenceEqual(storedHash);
            }
        }
    }
}
