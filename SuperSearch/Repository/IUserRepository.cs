using SuperSearch.Models;

namespace SuperSearch.Repository
{
    public interface IUserRepository
    {
        string RegisterUser(UserAddClass userAdd);
        List<User> GetAllUsers();
        string FirstLoginUpdate(FirstUserLogin user);
    }
}
