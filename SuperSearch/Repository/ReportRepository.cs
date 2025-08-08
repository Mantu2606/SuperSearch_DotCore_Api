using Microsoft.Data.SqlClient;
using SuperSearch.Models;

namespace SuperSearch.Repository
{
    public class ReportRepository : IReportRepository
    {
        private readonly string _connectionString;

        public ReportRepository()
        {
            _connectionString = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        }

        public int GetApprovedUserCount()
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [User] WHERE Isconfirm='APPROVED'", conn);
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }

        public int GetPendingUserCount()
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [User] WHERE Isconfirm='PENDING'", conn);
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }

        public int GetRejectedUserCount()
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [User] WHERE Isconfirm='REJECT'", conn);
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }

        public int GetAllUserRequestCount()
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [User]", conn);
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }

        public ReportClass GetSearchReport()
        {
            var report = new ReportClass();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                SqlCommand totalCmd = new SqlCommand("SELECT COUNT(*) FROM SearchHistory", conn);
                report.TotalSearchCount = (int)totalCmd.ExecuteScalar();

                SqlCommand mostCmd = new SqlCommand(@"
                    SELECT TOP 1 search_desc, COUNT(*) AS frequency 
                    FROM SearchHistory 
                    GROUP BY search_desc 
                    ORDER BY frequency DESC", conn);

                SqlDataReader reader = mostCmd.ExecuteReader();
                if (reader.Read())
                {
                    report.MostSearchKeyword = reader["search_desc"].ToString();
                    report.Frequency = Convert.ToInt32(reader["frequency"]);
                }
            }

            return report;
        }
    }
}
