
using Microsoft.Data.SqlClient;
using SuperSearch.Models;
namespace SuperSearch.Repository
{
    public class LoginRepository:ILoginRepository
    {
        private readonly string _connectionString;

        public LoginRepository()
        {
            _connectionString = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        }

        public bool IsAdmin(string email, string password)
        {
            return email == "vg9434120@gmail.com" && password == "123456";
        }

        public User? ValidateUser(string email, string password)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM [User] WHERE email=@Email AND password=@Password", conn);
                cmd.Parameters.AddWithValue("Email", email);
                cmd.Parameters.AddWithValue("Password", password);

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
                        Isconfirm = reader.GetString(6).ToUpper()
                    };
                }

                return null;
            }
        }
    }
}

