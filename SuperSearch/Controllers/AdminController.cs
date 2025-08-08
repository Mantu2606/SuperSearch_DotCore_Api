
using Microsoft.AspNetCore.Mvc;
using SuperSearch.Models;
using SuperSearch.Repository;

namespace SuperSearch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminRepository _adminRepository;

        public AdminController(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        [HttpPut]
        [Route("AllUserDetails")]
        public IActionResult GetUserData(Admin admin)
        {
            string password = "PassWord " + DateTime.Now.Ticks;

            if (admin.IsConfirm.ToUpper() == "APPROVED")
            {
                _adminRepository.ApproveUser(admin, password);
            }
            else if (admin.IsConfirm.ToUpper() == "REJECT")
            {
                _adminRepository.RejectUser(admin);
            }

            return Ok();
        }

        [HttpGet]
        [Route("GetAllUserRequest")]
        public IActionResult GetCountOfAllUserReq()
        {
            var users = _adminRepository.GetAllUsers();
            return new JsonResult(users);
        }

        [HttpGet]
        [Route("CountPendingRequest")]
        public IActionResult GetCountPendingUsers()
        {
            int count = _adminRepository.GetPendingUserCount();
            return Ok(count);
        }
    }
}


//using System;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.SignalR;
//using Microsoft.Data.SqlClient;
//using SuperSearch.Models;
//using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

//namespace SuperSearch.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AdminController : ControllerBase
//    {

//        public String connection = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
//        static int num = 0;
//        [HttpPut]
//        [Route("AllUserDetails")]
//        public IActionResult GetUserData(Admin admin)
//        {
//            string autopass = "PassWord " + num;
//            string sub = "";
//            string Message = "";
//            SqlConnection conn = new SqlConnection(connection);
//            if (admin.IsConfirm.ToUpper() == "APPROVED")
//            {

//                SqlCommand cmd = new SqlCommand("Update [User] set isconfirm=@Isconfirm where email=@Email", conn);
//                conn.Open();
//                cmd.Parameters.AddWithValue("Isconfirm", admin.IsConfirm);
//                cmd.Parameters.AddWithValue("Email", admin.email);
//                cmd.ExecuteNonQuery();
//                sub = " Registration Successfull..!";
//                Message = "Dear " + admin.email + " \n\n" + "\t\tThank You For Choosing Super SearchEngine." +
//                    "We Are Glad To Inform That, Your Registration On Super SearchEngine Website Is Successfully Done..!\n" + "Enter This Password For Login Your Account :" + autopass;
//                num++;
//                string message = "<b> Dear </b>" + admin.email + "<b> Thank You For Choosing Super SearchEngine. </b>" + "<p>\"We Are Glad To Inform That, Your Registration On Super SearchEngine Website Is Successfully Done..!</p>" + "<p>Enter This Password For Login Your Account : " + autopass + " </p><p>Welcome to our app! <a href=\"https://www.tpointtech.com/azure-creating-container\">Log in here</a>.</p>";
//                AutoEmail autoEmail = new AutoEmail();
//                autoEmail.SendEmail(sub, admin.email, message).Wait();
//                //SqlDataReader reader = cmd.ExecuteReader();
//                conn.Close();

//            }
//            else if (admin.IsConfirm.ToUpper() == "REJECT")
//            {
//                SqlCommand cmd = new SqlCommand("Update [User] set Isconfirm=@conform where email=@Email", conn);
//                cmd.Parameters.AddWithValue("conform", admin.IsConfirm);
//                cmd.Parameters.AddWithValue("Email", admin.email);
//                conn.Open();
//                cmd.ExecuteNonQuery();
//                sub = " Registation Failed..!";
//                Message = "Dear " + admin.email + "\n\n" +
//                    "\t\t We Are Sorry To Inform That, Your Registration On Super SearchEngine  Is Failed Due To Some Issue.. \n Please Try Again Later..!";

//                AutoEmail autoEmail = new AutoEmail();

//                autoEmail.SendEmailForReject(sub, admin.email, Message);
//            }
//            return Ok();

//        }
//        [HttpGet]
//        [Route("GetAllUserRequest")]

//        public JsonResult GetCountOfAllUserReq()
//        {
//            List<User> userlist = new List<User>();
//            SqlConnection conn = new SqlConnection(connection);



//            conn.Open();

//            SqlCommand cmd = new SqlCommand("SELECT * from [User]", conn);

//            SqlDataReader reader = cmd.ExecuteReader();

//            while (reader.Read())
//            {
//                User user = new User();
//                user.userId = reader.GetInt32(0);
//                user.username= reader.GetString(1);
//                user.email = reader.GetString(2);
//               // user.password = reader.GetString(3);
//                user.phone_no = reader.GetInt64(4);
//                user.registerdate = reader.GetDateTime(5);
//                user.Isconfirm = reader.GetString(6);

//                userlist.Add(user);

//            }
//            conn.Close();
//            return new JsonResult (userlist);
//        }


//        int countuser = 0;
//        [HttpGet]
//        [Route("CountPendingRequest")]
//        public int GetCountPendingUsers()
//        {
//            SqlConnection conn = new SqlConnection(connection);
//            conn.Open();
//            SqlCommand cmd = new SqlCommand("SELECT * from [User] WHERE Isconfirm='PENDING'", conn);
//            SqlDataReader reader = cmd.ExecuteReader();
//            while (reader.Read())
//            {

//                countuser++;

//            }
//            conn.Close();
//            return countuser;
//        }
//    }
//}
