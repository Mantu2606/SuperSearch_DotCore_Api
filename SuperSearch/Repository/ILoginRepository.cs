using SuperSearch.Models;

namespace SuperSearch.Repository
{
    public interface ILoginRepository
    {
        User? ValidateUser(string email, string password);
        bool IsAdmin(string email, string password);
    }
}
