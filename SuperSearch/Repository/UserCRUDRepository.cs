using Microsoft.Data.SqlClient;
using SuperSearch.Models;

namespace SuperSearch.Repository
{
    public class UserCRUDRepository:IUserCRUDRepository
    {
        private readonly string _connection;

        public UserCRUDRepository()
        {
            _connection = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        }

        public List<User> GetAllUsers()
        {
            List<User> users = new();
            using SqlConnection conn = new(_connection);
            SqlCommand cmd = new("SELECT * FROM [User]", conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    userId = reader.GetInt32(0),
                    username = reader.GetString(1),
                    email = reader.GetString(2),
                    password = reader.GetString(3),
                    phone_no = reader.GetInt64(4),
                    registerdate = reader.GetDateTime(5),
                    Isconfirm = reader.GetString(6)
                });
            }
            return users;
        }

        public List<User> GetPendingUsers()
        {
            List<User> users = new();
            using SqlConnection conn = new(_connection);
            SqlCommand cmd = new("SELECT * FROM [User] WHERE Isconfirm='PENDING'", conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    username = reader.GetString(1),
                    email = reader.GetString(2),
                    phone_no = reader.GetInt64(4),
                    registerdate = reader.GetDateTime(5),
                    Isconfirm = reader.GetString(6)
                });
            }
            return users;
        }

        public User GetUserById(int id)
        {
            using SqlConnection conn = new(_connection);
            SqlCommand cmd = new("SELECT * FROM [User] WHERE userId=@id", conn);
            cmd.Parameters.AddWithValue("id", id);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    userId = reader.GetInt32(0),
                    username = reader.GetString(1),
                    email = reader.GetString(2),
                    password = reader.GetString(3),
                    phone_no = reader.GetInt64(4),
                    registerdate = reader.GetDateTime(5),
                    Isconfirm = reader.GetString(6)
                };
            }
            return null!;
        }

        public bool UpdateUser(User user)
        {
            using SqlConnection conn = new(_connection);
            string query = "UPDATE [User] SET username=@username, email=@email, password=@password, phone_no=@phone_no, registerdate=@registerdate, Isconfirm=@Isconfirm WHERE userId=@userId";
            SqlCommand cmd = new(query, conn);
            cmd.Parameters.AddWithValue("@username", user.username);
            cmd.Parameters.AddWithValue("@email", user.email);
            cmd.Parameters.AddWithValue("@password", user.password);
            cmd.Parameters.AddWithValue("@phone_no", user.phone_no);
            cmd.Parameters.AddWithValue("@registerdate", user.registerdate);
            cmd.Parameters.AddWithValue("@Isconfirm", user.Isconfirm);
            cmd.Parameters.AddWithValue("@userId", user.userId);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteUser(int id)
        {
            using SqlConnection conn = new(_connection);
            SqlCommand checkCmd = new("SELECT userId FROM [User] WHERE userId=@id", conn);
            checkCmd.Parameters.AddWithValue("id", id);
            conn.Open();
            SqlDataReader reader = checkCmd.ExecuteReader();
            if (reader.Read())
            {
                conn.Close();
                using SqlConnection con = new(_connection);
                SqlCommand delCmd = new("DELETE FROM [User] WHERE userId=@userId", con);
                delCmd.Parameters.AddWithValue("@userId", id);
                con.Open();
                delCmd.ExecuteNonQuery();
                return true;
            }
            return false;
        }
    }


}

