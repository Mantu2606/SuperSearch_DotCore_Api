using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using SuperSearch.Models;
namespace SuperSearch.Models
{
    public class BikeRepository : IBikeRepository
    {
        string ConfConne = "Data Source=DESKTOP-O6CP2DD;Initial Catalog=BikeData;Integrated Security=True;TrustServerCertificate=True";

        public void AddBike(BikeUploadDto dto)
        {
            byte[] imageBytes = null;
            if(dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                using(var ms = new MemoryStream())
                {
                    dto.ImageFile.CopyTo(ms);
                    imageBytes = ms.ToArray();
                }
            }
            using (var conn = new SqlConnection(ConfConne))
            {
                var query = @"INSERT INTO Bikes2 (bikename, model, cc, brand, price, Year, ImageData)
                            VALUES (@bikename, @model, @cc, @brand, @price, @year, @imageData)";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@bikename", dto.Bikename);
                cmd.Parameters.AddWithValue("@model", dto.Model);
                cmd.Parameters.AddWithValue("@cc", dto.Cc);
                cmd.Parameters.AddWithValue("@brand", dto.Brand);
                cmd.Parameters.AddWithValue("@price", dto.Price);
                cmd.Parameters.AddWithValue("@year", dto.Year);
                cmd.Parameters.AddWithValue("@imageData", (object)imageBytes ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        //public List<object> SearchBike(string query)
        //{
        //    var results = new List<object>();
        //    using (var conn = new SqlConnection(ConfConne))
        //    {
        //        var cmd = new SqlCommand(@"SELECT * FROM Bikes2 WHERE bikename LIKE @q OR model LIKE @q OR brand LIKE @q", conn);
        //        cmd.Parameters.AddWithValue("@q", "%" + query + "%");

        //        conn.Open();
        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                byte[] imageBytes = reader["ImageData"] as byte[];
        //                string base64Image = imageBytes != null ? Convert.ToBase64String(imageBytes) : null;

        //                results.Add(new
        //                {
        //                    BikeId = reader["BikeId"],
        //                    Bikename = reader["bikename"],
        //                    Model = reader["model"],
        //                    Cc = reader["cc"],
        //                    Brand = reader["brand"],
        //                    Price = reader["price"],
        //                    Year = reader["Year"],
        //                    ImageBase64 = base64Image
        //                });
        //            }
        //        }
        //    }
        //    return results;
        //}

        public void UpdateBike(AddBike bike)
        {
            using var conn = new SqlConnection(ConfConne);
            conn.Open();
            var cmd = new SqlCommand("UPDATE Bikes2 SET bikeName=@bikename, model=@model, cc=@cc, brand=@brand, price=@price, Year=@year WHERE BikeId=@id", conn);
            cmd.Parameters.AddWithValue("bikename", bike.BikeName);
            cmd.Parameters.AddWithValue("model", bike.Model);
            cmd.Parameters.AddWithValue("brand", bike.Brand);
            cmd.Parameters.AddWithValue("cc", bike.CC);
            cmd.Parameters.AddWithValue("price", bike.Price);
            cmd.Parameters.AddWithValue("year", bike.Year);
            cmd.Parameters.AddWithValue("id", bike.BikeId);
            cmd.ExecuteNonQuery();
        }

        public AddBike GetBikeById(int id)
        {
            using var conn = new SqlConnection(ConfConne);
            conn.Open();
            var cmd = new SqlCommand("SELECT * FROM Bikes2 WHERE BikeId=@id", conn);
            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new AddBike
                {
                    BikeId = reader.GetInt32(0),
                    BikeName = reader.GetString(1),
                    Model = reader.GetString(2),
                    CC = reader.GetInt16(3),
                    Brand = reader.GetString(4),
                    Price = reader.GetDecimal(5),
                    Year = reader.GetInt16(6)
                };
            }
            return null;
        }

        //public bool DeleteBike(int id)
        //{
        //    using var conn = new SqlConnection(ConfConne);
        //    conn.Open();
        //    var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Bikes2 WHERE BikeId=@id", conn);
        //    checkCmd.Parameters.AddWithValue("id", id);
        //    var exists = (int)checkCmd.ExecuteScalar() > 0;
        //    if (!exists) return false;

        //    var deleteCmd = new SqlCommand("DELETE FROM Bikes2 WHERE BikeId=@id", conn);
        //    deleteCmd.Parameters.AddWithValue("id", id);
        //    deleteCmd.ExecuteNonQuery();
        //    return true;
        //}

        public List<AddBike> GetAllBikes()
        {
            var bikes = new List<AddBike>();
            using var conn = new SqlConnection(ConfConne);
            conn.Open();
            var cmd = new SqlCommand("SELECT * FROM Bikes2", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                bikes.Add(new AddBike
                {
                    BikeId = reader.GetInt32(0),
                    BikeName = reader.GetString(1),
                    Model = reader.GetString(2),
                    CC = reader.GetInt16(3),
                    Brand = reader.GetString(4),
                    Price = reader.GetDecimal(5),
                    Year = reader.GetInt16(6)
                });
            }
            return bikes;
        }

        public List<object> SearchBikes(string query)
        {
            var results = new List<object>();
            using (var conn = new SqlConnection(ConfConne))
            {
                var cmd = new SqlCommand(@"SELECT * FROM Bikes2 WHERE bikename LIKE @q OR model LIKE @q OR brand LIKE @q", conn);
                cmd.Parameters.AddWithValue("@q", "%" + query + "%");

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        byte[] imageBytes = reader["ImageData"] as byte[];
                        string base64Image = imageBytes != null ? Convert.ToBase64String(imageBytes) : null;

                        results.Add(new
                        {
                            BikeId = reader["BikeId"],
                            Bikename = reader["bikename"],
                            Model = reader["model"],
                            Cc = reader["cc"],
                            Brand = reader["brand"],
                            Price = reader["price"],
                            Year = reader["Year"],
                            ImageBase64 = base64Image
                        });
                    }
                }
            }
            return results;

        }

       public void DeleteBike(int id)
        {
            using var conn = new SqlConnection(ConfConne);
            conn.Open();
            var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Bikes2 WHERE BikeId=@id", conn);
            checkCmd.Parameters.AddWithValue("id", id);
            var exists = (int)checkCmd.ExecuteScalar() > 0;
          

            var deleteCmd = new SqlCommand("DELETE FROM Bikes2 WHERE BikeId=@id", conn);
            deleteCmd.Parameters.AddWithValue("id", id);
            deleteCmd.ExecuteNonQuery();
           
        }
    }
}
  
