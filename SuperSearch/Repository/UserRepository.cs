using Microsoft.Data.SqlClient;
using SuperSearch.Models;

namespace SuperSearch.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connstring;

        public UserRepository()
        {
            _connstring = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;TrustServerCertificate=True;Encrypt=True";
        }

        public string RegisterUser(UserAddClass userAdd)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connstring))
                {
                    conn.Open();
                    string query = "INSERT INTO [User] (username, email, phone_no, registerdate, Isconfirm) VALUES (@name, @email, @number, @date, @isconfirm)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("name", userAdd.username);
                    cmd.Parameters.AddWithValue("email", userAdd.email);
                    cmd.Parameters.AddWithValue("number", userAdd.phone_no);
                    cmd.Parameters.AddWithValue("date", DateTime.Now);
                    cmd.Parameters.AddWithValue("isconfirm", "PENDING");
                    cmd.ExecuteNonQuery();
                    return "Data Add Successful";
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            using (SqlConnection conn = new SqlConnection(_connstring))
            {
                string query = "SELECT * FROM [User]";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    User user = new User
                    {
                        userId = reader.GetInt32(0),
                        username = reader.GetString(1),
                        email = reader.GetString(2),
                        password = reader.IsDBNull(3) ? null : reader.GetString(3),
                        phone_no = reader.GetInt64(4),
                        registerdate = reader.GetDateTime(5),
                        Isconfirm = reader.GetString(6)
                    };
                    users.Add(user);
                }
            }
            return users;
        }

        public string FirstLoginUpdate(FirstUserLogin user)
        {
            using (SqlConnection conn = new SqlConnection(_connstring))
            using (SqlConnection conn1 = new SqlConnection(_connstring))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM [User] WHERE email=@Email AND password=@Password", conn);
                cmd.Parameters.AddWithValue("Email", user.email);
                cmd.Parameters.AddWithValue("Password", user.password);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int userId = reader.GetInt32(0);
                    conn1.Open();

                    SqlCommand updateCmd = new SqlCommand("UPDATE [User] SET password=@NewPass WHERE email=@Email AND userId=@Id", conn1);
                    updateCmd.Parameters.AddWithValue("NewPass", user.newpass);
                    updateCmd.Parameters.AddWithValue("Email", user.email);
                    updateCmd.Parameters.AddWithValue("Id", userId);

                    updateCmd.ExecuteNonQuery();
                    return "Password updated successfully";
                }
                else
                {
                    return "User not found";
                }
            }
        }
    }
}
