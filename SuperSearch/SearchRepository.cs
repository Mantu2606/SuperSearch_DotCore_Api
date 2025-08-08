using Microsoft.Data.SqlClient;
using SuperSearch.Models;

namespace SuperSearch
{
    public class SearchRepository
    {
        string _connectionString = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;TrustServerCertificate=True";

        public List<SearchHistory> GetSearchHistory(int userId)
        {
            List<SearchHistory> history = new List<SearchHistory>();
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("SELECT * FROM SearchHistory WHERE userid = @userid ORDER BY searchdate DESC", con);

            cmd.Parameters.AddWithValue("@userid", userId);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                history.Add(new SearchHistory
                {
                    SearchId = (int)reader["searchId"],
                    SearchDesc = reader["search_Desc"].ToString(),
                    UserId = reader["userid"] != DBNull.Value ? (int?)reader["userid"] : null,

                    SearchDate = (DateTime)reader["searchdate"]
                });
            }

            return history;
        }

        public void SaveSearch(SearchHistory searchHistory)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("INSERT INTO SearchHistory(search_Desc, userid, searchdate) " +
                "VALUES(@search_Desc, @userid, @searchdate)", con);

            cmd.Parameters.AddWithValue("@search_Desc", searchHistory.SearchDesc ?? "");
            cmd.Parameters.AddWithValue("@userid", searchHistory.UserId ?? (object)DBNull.Value);
            //  cmd.Parameters.AddWithValue("@bikeid", bikeId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@searchdate", DateTime.Now);

            con.Open();
            cmd.ExecuteNonQuery();
        }



    }
}
