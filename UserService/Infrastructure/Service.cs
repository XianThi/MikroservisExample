using UserService.Entities;
using UserService.Interfaces;

namespace UserService.Infrastructure
{
    public class Service : IUserService
    {
        private readonly IUserRepository _userRepository;
        public Service(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public Task AddUser(User user)
        {
            return _userRepository.AddUser(user);
        }

        public Task DeleteUserAsync(int id)
        {
            return _userRepository.DeleteUserAsync(id);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllUsersAsync();
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetUserByIdAsync(id);
        }

        public Task<User> Login(string username, string password)
        {
            return _userRepository.Login(username, password);
        }

        public Task<User> Register(string username, string password)
        {
            return _userRepository.Register(username, password);
        }

        public async Task<User> UpdateUser(User user)
        {
            return await _userRepository.UpdateUser(user);
        }
    }
}
