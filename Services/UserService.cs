using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserService : IUserService
    {
        // Mock database for demonstration
        private readonly List<UserModel> _users = new();

        public async Task<IEnumerable<UserModel>> GetAllUsersAsync()
        {
            return await Task.FromResult(_users);
        }

        public async Task<UserModel?> GetUserByIdAsync(Guid id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            return await Task.FromResult(user);
        }

        public async Task<UserModel> CreateUserAsync(UserModel user)
        {
            user.Id = Guid.NewGuid();
            user.CreatedAt = DateTime.UtcNow;
            _users.Add(user);
            return await Task.FromResult(user);
        }

        public async Task<bool> UpdateUserAsync(UserModel updatedUser)
        {
            var index = _users.FindIndex(u => u.Id == updatedUser.Id);
            if (index == -1) return false;

            _users[index] = updatedUser;
            return await Task.FromResult(true);
        }

        public async Task<bool> DeleteUserAsync(Guid id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;

            _users.Remove(user);
            return await Task.FromResult(true);
        }
    }
}