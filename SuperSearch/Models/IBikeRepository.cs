namespace SuperSearch.Models
{
    public interface IBikeRepository
    {
        void AddBike(BikeUploadDto  dto);

        List<object> SearchBikes(string query);

        void UpdateBike(AddBike bike);

        AddBike GetBikeById(int id);

        void DeleteBike(int id);

        List<AddBike> GetAllBikes();

    }

    public class Bike
    {
        public int BikeId { get; set; }

        public string? BikeName { get; set; }

        public string? Model { get; set; }

        public int CC { get; set; }

        public string Brand { get; set; }

        public decimal Price { get; set; }

        public int Year { get; set; }

        public string ImageBase64 { get; set; }

    }
}
