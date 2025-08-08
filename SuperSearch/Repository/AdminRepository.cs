
using Microsoft.Data.SqlClient;
using SuperSearch.Models;

namespace SuperSearch.Repository

{

public class AdminRepository : IAdminRepository
    {
        private readonly string _connectionString;
        static int num = 0;

        public AdminRepository()
        {
            _connectionString = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        }

        public void ApproveUser(Admin admin, string password)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("UPDATE [User] SET Isconfirm = @Isconfirm WHERE email = @Email", conn);
            cmd.Parameters.AddWithValue("Isconfirm", admin.IsConfirm);
            cmd.Parameters.AddWithValue("Email", admin.email);
            conn.Open();
            cmd.ExecuteNonQuery();

            string sub = "Registration Successfull..!";
            string message = $"<b>Dear {admin.email}</b>,<br/><br/>" +
                             $"Thank You For Choosing Super SearchEngine.<br/>" +
                             $"We are glad to inform you that your registration is successful.<br/>" +
                             $"<b>Password: {password}</b><br/><br/>" +
                             $"<a href='https://www.tpointtech.com/azure-creating-container'>Log in here</a>";

            AutoEmail autoEmail = new AutoEmail();
            autoEmail.SendEmail(sub, admin.email, message).Wait();

            num++;
        }

        public void RejectUser(Admin admin)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("UPDATE [User] SET Isconfirm = @Isconfirm WHERE email = @Email", conn);
            cmd.Parameters.AddWithValue("Isconfirm", admin.IsConfirm);
            cmd.Parameters.AddWithValue("Email", admin.email);
            conn.Open();
            cmd.ExecuteNonQuery();

            string sub = "Registration Failed..!";
            string msg = $"Dear {admin.email},\n\n" +
                         $"We are sorry to inform you that your registration failed due to some issues.\n" +
                         $"Please try again later.";

            AutoEmail autoEmail = new AutoEmail();
            autoEmail.SendEmailForReject(sub, admin.email, msg);
        }

        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM [User]", conn);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    userId = reader.GetInt32(0),
                    username = reader.GetString(1),
                    email = reader.GetString(2),
                    phone_no = reader.GetInt64(4),
                    registerdate = reader.GetDateTime(5),
                    Isconfirm = reader.GetString(6)
                });
            }
            return users;
        }

        public int GetPendingUserCount()
        {
            int count = 0;
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [User] WHERE Isconfirm = 'PENDING'", conn);
            count = (int)cmd.ExecuteScalar();
            return count;
        }
    }
}


