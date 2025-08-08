using Microsoft.AspNetCore.Mvc;
using SuperSearch.Models;

using SuperSearch.Repository;

using Microsoft.AspNetCore.Mvc;
using SuperSearch.Models;
using SuperSearch.Repository;
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SuperSearch.Models;

namespace SuperSearch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserCRUDController : ControllerBase
    {
        private readonly IUserCRUDRepository _repository;

        public UserCRUDController(IUserCRUDRepository cRUDRepository)
        {
            _repository =  cRUDRepository;
        }

        [HttpGet]
        public IActionResult ShowUsers()
        {
            var users = _repository.GetAllUsers();
            return new JsonResult(users);
        }

        [HttpGet("getuserdata")]
        public IActionResult GetUserData()
        {
            var users = _repository.GetPendingUsers();
            return Ok(users);
        }

        [HttpPut]
        public IActionResult UpdateUser(User user)
        {
            bool result = _repository.UpdateUser(user);
            return result ? new JsonResult("User updated successfully") : new JsonResult("User not found");
        }

        [HttpDelete]
        public IActionResult DeleteUser(int id)
        {
            bool result = _repository.DeleteUser(id);
            return result ? Ok() : BadRequest("User Not Found....");
        }

        [HttpGet("GetUserDetails")]
        public IActionResult GetUserById(int userid)
        {
            var user = _repository.GetUserById(userid);
            return user != null ? Ok(user) : BadRequest("Something Wrong...........");
        }
    }
}





//using System.Data;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Data.SqlClient;
//using SuperSearch.Models;

//namespace SuperSearch.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class UserCRUDController : ControllerBase
//    {
//        public String connection = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

//        [HttpGet]
//        public JsonResult ShowUsers()
//        {
//            List<User> Users = new List<User>();
//            SqlConnection conn = new SqlConnection(connection);
//            string query = "select * from [User]";
//            SqlCommand cmd = new SqlCommand(query, conn);
//            conn.Open();

//            SqlDataReader reader = cmd.ExecuteReader();

//            while (reader.Read())
//            {
//                User User = new User
//                {
//                    userId = Convert.ToInt32(reader["userId"]),
//                    username = reader["username"].ToString(),
//                    email = reader["email"].ToString(),
//                    password = reader["password"].ToString(),
//                    phone_no = Convert.ToInt64(reader["phone_no"]),
//                    registerdate = Convert.ToDateTime(reader["registerdate"]),
//                    Isconfirm = reader["Isconfirm"].ToString()

//                };
//                Users.Add(User);

//            }

//            conn.Close();
//            return new JsonResult(Users);    
//        }


//        [HttpGet]
//        [Route("getuserdata")]
//        public IActionResult getuserdata()
//        {
//            List<User> users = new List<User>();
//            SqlConnection conn = new SqlConnection(connection);
//            SqlCommand sql = new SqlCommand("SELECT * from [User] WHERE Isconfirm='PENDING'", conn);

//            conn.Open();
//            SqlDataReader read = sql.ExecuteReader();
//            while (read.Read())
//            {
//                User user = new User();
//                user.username = read.GetString(1);
//                user.email = read.GetString(2);
//                user.phone_no = read.GetInt64(4);
//                user.registerdate = read.GetDateTime(5);
//                user.Isconfirm = read.GetString(6);
//                users.Add(user);
//            }

//            conn.Close();
//            return Ok(users);
//            }



//        [HttpPut]
//        public JsonResult UpdateUser(User user)
//        {
//            SqlConnection conn = new SqlConnection(connection);

//            string query = "UPDATE [User] SET username=@username, email=@email, password=@password, phone_no=@phone_no, registerdate=@registerdate, Isconfirm=@Isconfirm WHERE userId=@userId";
//            SqlCommand cmd = new SqlCommand(query, conn);
//            cmd.Parameters.AddWithValue("@username", user.username);
//            cmd.Parameters.AddWithValue("@email", user.email);
//            cmd.Parameters.AddWithValue("@password", user.password);
//            cmd.Parameters.AddWithValue("@phone_no", user.phone_no);
//            cmd.Parameters.AddWithValue("@registerdate", user.registerdate);
//            cmd.Parameters.AddWithValue("@Isconfirm", user.Isconfirm);
//            cmd.Parameters.AddWithValue("@userId", user.userId);

//            conn.Open();
//            int rows = cmd.ExecuteNonQuery();

//            conn.Close();

//            return rows > 0 ? new JsonResult("User updated successfully") : new JsonResult("User not found");
//        }


//        [HttpDelete()]
//        public IActionResult DeleteUser(int id)
//        {

//            SqlConnection conn = new SqlConnection(connection);
//            SqlConnection con=new SqlConnection(connection);
//            conn.Open();
//            SqlCommand cmd2 = new SqlCommand("Select userId from [User] where userId=@id",conn);
//            cmd2.Parameters.AddWithValue("id",id);
//            string query = "DELETE FROM [User] WHERE userId=@userId";
//            SqlDataReader read = cmd2.ExecuteReader();
//            if (read.Read())
//            {
//                conn.Close();
//                con.Open();
//                SqlCommand cmd = new SqlCommand(query, con);
//                cmd.Parameters.AddWithValue("@userId", id);
//                cmd.ExecuteNonQuery();
//                con.Close();
//                return Ok();
//            }
//            else
//            {

//                return BadRequest("User Not Found....");
//            }

//        }
//        [HttpGet]
//        [Route("GetUserDetails")]
//        public IActionResult getuserById(int userid)
//        {
//            SqlConnection con = new SqlConnection(connection);
//            con.Open();

//            SqlCommand cmd = new SqlCommand("Select * from [User] where userId=@id",con);
//            cmd.Parameters.AddWithValue("id",userid);
//            SqlDataReader read = cmd.ExecuteReader();
//            if (read.Read())
//            {
//                User user = new User();
//                user.userId = read.GetInt32(0);
//                user.username = read.GetString(1);
//                user.email = read.GetString(2);
//                user.password = read.GetString(3);
//                user.phone_no = read.GetInt64(4);
//                user.registerdate = read.GetDateTime(5);
//                user.Isconfirm = read.GetString(6);

//                con.Close();
//                return Ok(user);
//            }
//            else 
//            {
//                return BadRequest("Something Wrong...........");
//            }

//        }



//        }




//    }



