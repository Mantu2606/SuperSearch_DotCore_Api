using SuperSearch.Models;
using Microsoft.AspNetCore.Http;

namespace SuperSearch.Repository
{
    public interface IBikeSearchRepository
    {
        void AddBike(BikeUploadDto dto);
        List<Bike> SearchBikes(string keyword);
    }
}
