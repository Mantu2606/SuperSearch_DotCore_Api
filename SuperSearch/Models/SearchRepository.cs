using Microsoft.Data.SqlClient;

namespace SuperSearch.Models
{
    public class SaveSearchHistory
    {
        private readonly string _connectionString;
        public SaveSearchHistory(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaulConnection"); 
        }
        public void SaveSearch(SearchHistory seahistory)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("INSERT INTO SearchHistory(search_Desc, userid, searchdate) " +
                "VALUES(@search_Desc, @userid, @searchdate)", con);

            cmd.Parameters.AddWithValue("@search_Desc", seahistory.SearchDesc ?? "");
            cmd.Parameters.AddWithValue("@userid", seahistory.UserId ?? (object)DBNull.Value);
            //  cmd.Parameters.AddWithValue("@bikeid", bikeId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@searchdate", DateTime.Now);

            con.Open();
            cmd.ExecuteNonQuery();
        }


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
        public List<SearchHistory> GetUsersSearchHistory()
        {
            List<SearchHistory> history = new List<SearchHistory>();
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("SELECT * FROM SearchHistory ", con);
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


    }
}
