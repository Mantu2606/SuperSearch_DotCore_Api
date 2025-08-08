using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SuperSearch.Models;

namespace SuperSearch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        string connection = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        static int num = 1;
        [HttpPut]
        public IActionResult UpdateUser(ConfirmUser user)
        {
            string autopass = "PassWord" + num;
            string sub = "";
            string Message = "";

            SqlConnection conn = new SqlConnection(connection);
            if (user.isconfirm.ToUpper() == "APPROVED")
            {

                conn.Open();
                SqlCommand cmd = new SqlCommand("Update [User] set Isconfirm=@conform,password=@password where email=@Email", conn);
                cmd.Parameters.AddWithValue("conform", user.isconfirm);
                cmd.Parameters.AddWithValue("Email", user.email);
                cmd.Parameters.AddWithValue("password", autopass);
                cmd.ExecuteNonQuery();
                sub = " Registration Successfull..!";
                Message = "Dear " + user.email + " \n\n" + "\t\tThank You For Choosing Super SearchEngine." +
                    "We Are Glad To Inform That, Your Registration On Super SearchEngine Website Is Successfully Done..!\n" + "Enter This Password For Login Your Account :" + autopass;
                num++;
                string message = "<b> Dear </b>" + user.email + "<b> Thank You For Choosing Super SearchEngine. </b>" + "<p>\"We Are Glad To Inform That, Your Registration On Super SearchEngine Website Is Successfully Done..!</p>" + "<p>Enter This Password For Login Your Account :" + autopass + " </p><p>Welcome to our app! <a href=\"http://localhost:52214/\">Log in here</a>.</p>";
                AutoEmail autoEmail = new AutoEmail();
                autoEmail.SendEmail(sub, user.email, message).Wait();


            }
            else if (user.isconfirm.ToUpper() == "REJECT")
            {

                SqlCommand cmd = new SqlCommand("Update [User] set Isconfirm=@conform where email=@Email", conn);
                cmd.Parameters.AddWithValue("conform", user.isconfirm);
                cmd.Parameters.AddWithValue("Email", user.email);
                conn.Open();
                cmd.ExecuteNonQuery();
                sub = " Registation Failed..!";
                Message = "Dear " + user.email + "\n\n" +
                    "\t\t We Are Sorry To Inform That, Your Registration On Super SearchEngine  Is Failed Due To Some Issue.. \n Please Try Again Later..!";

                AutoEmail autoEmail = new AutoEmail();

                autoEmail.SendEmailForReject(sub, user.email, Message);
            }
            conn.Close();
            return Ok();

        }
    }
}