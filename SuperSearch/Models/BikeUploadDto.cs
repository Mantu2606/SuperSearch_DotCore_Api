namespace SuperSearch.Models;
using Microsoft.AspNetCore.Http;

public class BikeUploadDto
{
    public string Bikename { get; set; }
    public string Model { get; set; }
    public short Cc { get; set; }
    public string Brand { get; set; }
    public decimal Price { get; set; }
    public short Year { get; set; }
    public IFormFile ImageFile { get; set; }

}
