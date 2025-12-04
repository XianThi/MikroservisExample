using UserService.Entities;

namespace UserService.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(int id);
        Task AddUser(User user);
        Task DeleteUserAsync(int id);
        Task<User> UpdateUser(User user);
        Task<User> Login(string username, string password);
        Task<User> Register(string username, string password);
    }
}
