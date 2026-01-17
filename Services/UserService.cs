using Backend.Models;

namespace Backend.Services
{
    public class UserService : IUserService
    {
        private readonly List<User> _users = new();
        private int _nextId = 1;
        private readonly object _lock = new();

        public IEnumerable<User> GetAll()
        {
            lock (_lock) { return _users.ToList(); }
        }

        public User? Get(int id)
        {
            lock (_lock) { return _users.FirstOrDefault(u => u.Id == id); }
        }

        public User Create(User user)
        {
            lock (_lock)
            {
                user.Id = _nextId++;
                _users.Add(user);
                return user;
            }
        }

        public User? Update(int id, User user)
        {
            lock (_lock)
            {
                var existing = _users.FirstOrDefault(u => u.Id == id);
                if (existing == null) return null;
                existing.Name = user.Name;
                existing.Email = user.Email;
                return existing;
            }
        }

        public bool Delete(int id)
        {
            lock (_lock)
            {
                var existing = _users.FirstOrDefault(u => u.Id == id);
                if (existing == null) return false;
                _users.Remove(existing);
                return true;
            }
        }
    }
}
