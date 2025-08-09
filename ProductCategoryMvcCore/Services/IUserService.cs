using ProductCategoryMvcCore.Models;

namespace ProductCategoryMvcCore.Services
{
    public interface IUserService
    {
        Task<User?> GetUserByEmail(string email);
        Task<User?> GetUserById(string userId);
        Task<bool> CreateUser(string email, string password, List<string>? roles = null);
        Task<bool> ValidateUser(string email, string password);
        Task<List<User>> GetAllUsers();
        Task<bool> UpdateUserRoles(string userId, List<string> newRoles);
    }
}
