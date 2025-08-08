using Microsoft.AspNetCore.Mvc;
using SuperSearch.Models;
using SuperSearch.Repository;

namespace SuperSearch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportGenerateController : ControllerBase
    {
        private readonly IReportRepository _reportRepo;

        public ReportGenerateController(IReportRepository reportRepo)
        {
            _reportRepo = reportRepo;
        }

        [HttpGet("ApprovedCount")]
        public IActionResult GetCountApprovedUsers()
        {
            return Ok(_reportRepo.GetApprovedUserCount());
        }

        [HttpGet("PendingCount")]
        public IActionResult GetCountPendingUsers()
        {
            return Ok(_reportRepo.GetPendingUserCount());
        }

        [HttpGet("RejectCount")]
        public IActionResult GetRejectedUserCount()
        {
            return Ok(_reportRepo.GetRejectedUserCount());
        }

        [HttpGet("SearchCount")]
        public IActionResult GetTotalSearchCount()
        {
            try
            {
                var report = _reportRepo.GetSearchReport();
                return Ok(report);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("GetAllUserRequest")]
        public IActionResult GetCountOfAllUserReq()
        {
            return Ok(_reportRepo.GetAllUserRequestCount());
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
//    public class ReportGenerateController : ControllerBase
//    {
//        public string connection = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
//        //TOTAL COUNT

//        //Approved_User_Count

//        int ApprovedCount = 0;
//        [HttpGet]
//        [Route("ApprovedCount")]
//        public int GetCountApprovedUSers()
//        {
//            SqlConnection conn = new SqlConnection(connection);

//            conn.Open();

//            SqlCommand cmd = new SqlCommand("SELECT * from [User] WHERE Isconfirm='APPROVED'", conn);

//            SqlDataReader reader = cmd.ExecuteReader();

//            while (reader.Read())
//            {
//                ApprovedCount++;
//            }
//            conn.Close();
//            return ApprovedCount;
//        }

//        int pendingCount = 0;
//        [HttpGet]
//        [Route("PendingCount")]
//        public int GetCountPendingUsers()
//        {
//            SqlConnection conn = new SqlConnection(connection);

//            conn.Open();
//            SqlCommand cmd = new SqlCommand("SELECT * from [User] WHERE Isconfirm='PENDING'", conn);
//            SqlDataReader reader = cmd.ExecuteReader();
//            while (reader.Read())
//            {

//                pendingCount++;

//            }
//            conn.Close();

//            return pendingCount;
//        }




//        int rejectedCount = 0;

//        [HttpGet]
//        [Route("RejectCount")]

//        public int GetRejectedUserCount()
//        {
//            SqlConnection conn = new SqlConnection(connection);

//            conn.Open();

//            SqlCommand cmd = new SqlCommand("SELECT * FROM [User] WHERE Isconfirm= 'REJECT'", conn);

//            SqlDataReader reader = cmd.ExecuteReader();

//            while (reader.Read())
//            {
//                rejectedCount++;
//            }
//            conn.Close();

//            return rejectedCount;
//        }


//        [HttpGet]
//        [Route("SearchCount")]

//        public IActionResult GetTotalSearchCount()
//        {
//            ReportClass reportClass = new ReportClass();
//            try
//            {
//                int totalsearch = 0;
//                string mostsearchkeyword = "";
//                int count = 0;

//                SqlConnection con = new SqlConnection(connection);

//                con.Open();

//                string totalsearchquery = "SELECT COUNT(*) FROM SearchHistory";

//                SqlCommand cmd = new SqlCommand(totalsearchquery, con);

//                totalsearch = (int)cmd.ExecuteScalar();

//                string MostSearchKeywordQuery = @"SELECT TOP 1 search_Desc,
//                                    COUNT(*) as frequency FROM SearchHistory 
//                                    GROUP BY search_desc 
//                                    ORDER BY frequency DESC";

//                SqlCommand cmd1 = new SqlCommand(MostSearchKeywordQuery, con);

//                SqlDataReader reader = cmd1.ExecuteReader();

//                if (reader.Read())
//                {
//                    mostsearchkeyword = reader["search_Desc"].ToString();
//                    count = Convert.ToInt32(reader["frequency"]);
//                }

//                con.Close();

//                //var result = new
//                //{
//                //    TotalSearchCount = totalsearch,
//                //    MostSearchKeyword = mostsearchkeyword,
//                //    Frequency = count
//                //};


//                reportClass.TotalSearchCount = totalsearch;
//                reportClass.MostSearchKeyword = mostsearchkeyword;
//                reportClass.Frequency = count;

//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Internal server error: {ex.Message}");
//            }



//            return Ok(reportClass);
//        }

//        int allrequest = 0;
//        [HttpGet]
//        [Route("GetAllUserRequest")]

//        public int GetCountOfAllUserReq()
//        {
//            SqlConnection conn = new SqlConnection(connection);



//            conn.Open();

//            SqlCommand cmd = new SqlCommand("SELECT * from [User]", conn);

//            SqlDataReader reader = cmd.ExecuteReader();

//            while (reader.Read())
//            {
//                allrequest++;

//            }
//            conn.Close();
//            return allrequest;
//        }
//    }
//}
