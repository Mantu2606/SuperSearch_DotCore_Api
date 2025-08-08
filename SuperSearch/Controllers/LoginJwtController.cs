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
    public class LoginJwtController : ControllerBase
    {
        private readonly JwtTokenService _jwtService;
        private readonly ILoginRepository _userRepository;

        public LoginJwtController(JwtTokenService jwtService, ILoginRepository userRepository)
        {
            _jwtService = jwtService;
            _userRepository = userRepository;
        }

        [HttpPost("Login")]
        public IActionResult LoginPage([FromBody] Login login)
        {
            if (_userRepository.IsAdmin(login.Email, login.Password))
            {
                var token = _jwtService.GenerateToken(login.Email);
                return Ok(new { success = true, role = "admin", token });
            }

            var user = _userRepository.ValidateUser(login.Email, login.Password);

            if (user != null)
            {
                var token = _jwtService.GenerateToken(user.email);
                return Ok(new { success = true, role = "user", token, user });
            }

            return Unauthorized("Invalid credentials");
        }
    }
}










//using System.Data;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Data.SqlClient;
//using SuperSearch.Models;

//namespace SuperSearch.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class LoginJwtController : ControllerBase
//    {
//        private readonly JwtTokenService _jwtService;
//        private string connstring = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
//        public LoginJwtController(JwtTokenService jwtService)
//        {
//            _jwtService = jwtService;
//        }

//        [HttpPost("Login")]
//        public IActionResult LoginPage([FromBody] Login login)
//        {

//            SqlConnection conn = new SqlConnection(connstring);
//            conn.Open();
//            SqlCommand cmd = new SqlCommand("Select * from [User] where email=@Email and password=@Password ", conn);
//            cmd.Parameters.AddWithValue("Email", login.Email);
//            cmd.Parameters.AddWithValue("Password", login.Password);
//            SqlDataReader reader = cmd.ExecuteReader();


//            if (login.Email == "vg9434120@gmail.com" && login.Password == "1234")
//            {
//                var token = _jwtService.GenerateToken(login.Email);
//                //return Ok(new { token });
//                return Ok(new{ success=true,role="admin",token });
//            }

//            else if (reader.Read())
//            {
//                User user = new User();
//                user.userId = reader.GetInt32(0);
//                user.username = reader.GetString(1);
//                user.email = reader.GetString(2);
//                user.password = reader.GetString(3);
//                user.phone_no = reader.GetInt64(4);
//                user.registerdate = reader.GetDateTime(5);
//                user.Isconfirm = reader.GetString(6).ToUpper();
//                var token = _jwtService.GenerateToken(user.email);


//                Console.WriteLine("success");
//                //return new JsonResult("Success");
//                return Ok(new { success = true, role = "user",token ,  user});
//            }

//            else 
//            {
//                return Unauthorized("Invalid credentials");
//            }



//        }


//    }
//}
