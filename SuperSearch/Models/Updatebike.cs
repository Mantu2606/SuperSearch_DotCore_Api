using System.ComponentModel.DataAnnotations;

namespace SuperSearch.Models
{
    public class AddBike
    {
        public int BikeId { get; set; }
        public string BikeName { get; set; }
        public string Model { get; set; }
        public short CC { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }
        public short Year { get; set; }
        //public string ImageBase64 { get; set; } // for frontend display
    }

}
