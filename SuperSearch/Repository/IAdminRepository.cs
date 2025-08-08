using SuperSearch.Models;


namespace SuperSearch.Repository
{
    public interface IAdminRepository
    {

        void ApproveUser(Admin admin, string password);
        void RejectUser(Admin admin);
        List<User> GetAllUsers();
        int GetPendingUserCount();
    }
}
