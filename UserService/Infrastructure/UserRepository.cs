using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.Entities;
using UserService.Interfaces;

namespace UserService.Infrastructure
{
    public class UserRepository : IUserRepository
    {
        private readonly UserDbContext _context;
        public UserRepository(UserDbContext context)
        {
            _context = context;
        }
        public Task AddUser(User user)
        {
            _context.Users.Add(user);
            return _context.SaveChangesAsync();
        }

        public Task DeleteUserAsync(int id)
        {
            _context.Users.Remove(new User { Id = id });
            return _context.SaveChangesAsync();


        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();

        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Id == id);

        }

        public async Task<User> Login(string username, string password)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Username == username && x.Password == password);
        }

        public Task<User> Register(string username, string password)
        {
            if( _context.Users.Any(x => x.Username == username))
            {
                return Task.FromResult<User>(null);
            }
            var user = new User
            {
                Username = username,
                Password = password,
                Role = "User"
            };
            _context.Users.Add(user);
            return _context.SaveChangesAsync().ContinueWith(t => user);
        }

        public async Task<User> UpdateUser(User user)
        {
            _context.Users.Update(user);
            return await _context.SaveChangesAsync().ContinueWith(t => user);
        }
    }
}
