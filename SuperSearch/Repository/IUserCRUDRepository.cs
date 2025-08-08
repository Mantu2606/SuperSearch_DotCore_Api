using SuperSearch.Models;

namespace SuperSearch.Repository
{
    public interface IUserCRUDRepository
    {

        List<User> GetAllUsers();
        List<User> GetPendingUsers();
        User GetUserById(int id);
        bool UpdateUser(User user);
        bool DeleteUser(int id);
    }
}
