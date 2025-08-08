
using Microsoft.AspNetCore.Mvc;
using SuperSearch.Models;
using SuperSearch.Repository;

namespace SuperSearch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        private readonly IBikeSearchRepository _bikeRepository;

        public ImageController(IBikeSearchRepository bikeRepository)
        {
            _bikeRepository = bikeRepository;
        }

        [HttpPost("add")]
        public IActionResult AddBike([FromForm] BikeUploadDto dto)
        {
            try
            {
                _bikeRepository.AddBike(dto);
                return Ok(new { message = "Bike added successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpGet("search")]
        public IActionResult SearchBikes(string keyword)
        {
            var bikes = _bikeRepository.SearchBikes(keyword);
            return Ok(bikes);
        }
    }
}



//using System.Security.Principal;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Http.HttpResults;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Data.SqlClient;
//using SuperSearch.Models;
//using System.IO;

//namespace SuperSearch.Controllers
//{
//    [Route("api/[controller]")]  
//    [ApiController]
//    public class ImageController : ControllerBase
//    {
//        string connectionString = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

//        [HttpPost("add")]

//        public IActionResult AddBike([FromForm] BikeUploadDto dto)
//        {
//            try
//            {
//                byte[] imageBytes = null;

//                if (dto.ImageFile != null && dto.ImageFile.Length > 0)
//                {
//                    using (var ms = new MemoryStream())
//                    {
//                        dto.ImageFile.CopyTo(ms);
//                        imageBytes = ms.ToArray();
//                    }
//                }

//                // var connStr = _configuration.GetConnectionString("DefaultConnection");

//                using (var conn = new SqlConnection(connectionString))
//                {
//                    var query = @"INSERT INTO Bikes2 (bikename, model, cc, brand, price, Year, ImageData)
//                  VALUES (@bikename, @model, @cc, @brand, @price, @year, @imageData)";
//                    var cmd = new SqlCommand(query, conn);
//                    cmd.Parameters.AddWithValue("@bikename", dto.Bikename);
//                    cmd.Parameters.AddWithValue("@model", dto.Model);
//                    cmd.Parameters.AddWithValue("@cc", dto.Cc);
//                    cmd.Parameters.AddWithValue("@brand", dto.Brand);
//                    cmd.Parameters.AddWithValue("@price", dto.Price);
//                    cmd.Parameters.AddWithValue("@year", dto.Year);
//                    cmd.Parameters.AddWithValue("@imageData", (object)imageBytes ?? DBNull.Value);

//                    conn.Open();
//                    cmd.ExecuteNonQuery();
//                }

//                return Ok(new { message = "Bike added successfully" });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Internal Server Error: {ex.Message}");
//            }
//        }
//        [HttpGet("search")]
//        public IActionResult SearchBikes(string keyword)
//        {
//            var bikes = new List<Bike>();
//            //var connStr = _configuration.GetConnectionString("connectionString");

//            using (var conn = new SqlConnection(connectionString))
//            {
//                var query = @"SELECT * FROM Bikes2 
//                   WHERE bikename LIKE @keyword OR brand LIKE @keyword OR model LIKE @keyword";
//                var cmd = new SqlCommand(query, conn);
//                cmd.Parameters.AddWithValue("@keyword", $"%{keyword}%");

//                conn.Open();
//                var reader = cmd.ExecuteReader();
//                while (reader.Read())
//                {
//                    var imageData = reader["ImageData"] as byte[];
//                    string base64 = imageData != null ? Convert.ToBase64String(imageData) : null;

//                    bikes.Add(new Bike
//                    {
//                        BikeId = Convert.ToInt32(reader["BikeId"]),
//                        BikeName = reader["bikename"].ToString(),
//                        Model = reader["model"].ToString(),
//                        CC = Convert.ToInt16(reader["cc"]),
//                        Brand = reader["brand"].ToString(),
//                        Price = Convert.ToDecimal(reader["price"]),
//                        Year = Convert.ToInt16(reader["Year"]),
//                        ImageBase64 = base64
//                    });
//                }
//                conn.Close();
//            }
//            return Ok(bikes);
//        }
//    }
//}

