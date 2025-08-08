using Microsoft.AspNetCore.Mvc;
using SuperSearch.Models;
using SuperSearch.Repository;

namespace SuperSearch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpPost("UserRegister")]
        public IActionResult UserRegister(UserAddClass userAdd)
        {
            var result = _userRepository.RegisterUser(userAdd);
            if (result.StartsWith("Error"))
                return StatusCode(500, result);
            return Ok(result);
        }

        [HttpGet("getuserdata")]
        public IActionResult GetUserData()
        {
            var users = _userRepository.GetAllUsers();
            return Ok(users);
        }

        [HttpPut("UserFirstLogin")]
        public IActionResult FirstLoginUpdate(FirstUserLogin user)
        {
            var result = _userRepository.FirstLoginUpdate(user);
            if (result == "User not found")
                return BadRequest(result);
            return Ok(result);
        }
    }
}




//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Data.SqlClient;
//using SuperSearch.Models;

//namespace SuperSearch.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class UserController : ControllerBase
//    {
//        private string connstring = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
//        [HttpPost]
//        [Route("UserRegister")]

//        public IActionResult UserRegister(UserAddClass useradd)
//        {
//            User user = new User();
//            SqlConnection conn = new SqlConnection(connstring);

//            DateTime registerdate = DateTime.Now;
//            string Isconfirm = "PENDING";
//            conn.Open();
//            try
//            {
//                SqlCommand sql = new SqlCommand("Insert Into [User] (username,email,phone_no,registerdate,Isconfirm) values (@name,@email,@number,@date,@isconfirm)", conn);
//                sql.Parameters.AddWithValue("name", useradd.username);
//                sql.Parameters.AddWithValue("email", useradd.email);

//                sql.Parameters.AddWithValue("number", useradd.phone_no);
//                sql.Parameters.AddWithValue("date", registerdate);
//                sql.Parameters.AddWithValue("isconfirm", Isconfirm);
//                Console.WriteLine("data Add");
//                sql.ExecuteNonQuery();

//            }
//            catch (Exception e)
//            {
//                Console.WriteLine(e);
//            }
//            conn.Close();
//            return Ok("Data Add Successful");

//        }
//        [HttpGet]
//        [Route("getuserdata")]
//        public IActionResult getuserdata()
//        {
//            List<User> users = new List<User>();
//            SqlConnection conn = new SqlConnection(connstring);
//            SqlCommand sql = new SqlCommand("select * from [User]", conn);

//            conn.Open();
//            SqlDataReader read = sql.ExecuteReader();
//            while (read.Read())
//            {
//                User user = new User();
//                user.userId = read.GetInt32(0);
//                user.username = read.GetString(1);
//                user.email = read.GetString(2);
//                user.password = read.GetString(3);
//                user.phone_no = read.GetInt64(4);
//                user.registerdate = read.GetDateTime(5);
//                user.Isconfirm = read.GetString(6);
//                users.Add(user);
//            }
//            return Ok(users);
//        }
//        [HttpPut]
//        [Route("UserFirstLogin")]
//        public IActionResult LoginFirstUser(FirstUserLogin user)
//            {
//            SqlConnection conn = new SqlConnection(connstring);
//            SqlConnection conn1 = new SqlConnection(connstring);
//            conn.Open();
//            SqlCommand cmd = new SqlCommand("select * from [User] where email=@email and password=@password",conn);
//            cmd.Parameters.AddWithValue("email",user.email);
//            cmd.Parameters.AddWithValue("password",user.password);
//            SqlDataReader read = cmd.ExecuteReader();
//            if (read.Read())
//            {
//                conn1.Open();             
//                int id = read.GetInt32(0);
//                SqlCommand cmd2 = new SqlCommand("Update [User] set password=@password where email=@Email and userId=@id",conn1);
//                cmd2.Parameters.AddWithValue("password", user.newpass);
//                cmd2.Parameters.AddWithValue("Email", user.email);
//                cmd2.Parameters.AddWithValue("id", id);
//                cmd2.ExecuteNonQuery();
//            }
//            else 
//            {
//                return BadRequest("User Not Found...........");
//            }
//                conn.Close();
//            return Ok();
//         }
//    }
//}
