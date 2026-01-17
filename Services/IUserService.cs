using Backend.Models;

namespace Backend.Services
{
    public interface IUserService
    {
        IEnumerable<User> GetAll();
        User? Get(int id);
        User Create(User user);
        User? Update(int id, User user);
        bool Delete(int id);
    }
}
