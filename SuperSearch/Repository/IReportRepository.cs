using SuperSearch.Models;

namespace SuperSearch.Repository
{
    public interface IReportRepository
    {
        int GetApprovedUserCount();
        int GetPendingUserCount();
        int GetRejectedUserCount();
        int GetAllUserRequestCount();
        ReportClass GetSearchReport();
    }
}
