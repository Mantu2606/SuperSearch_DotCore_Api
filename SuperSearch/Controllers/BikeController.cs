using System.Data; 
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SuperSearch.Models;


namespace SuperSearch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BikeController : ControllerBase
    {
        private readonly IBikeRepository _blogRepository;

        public BikeController(IBikeRepository blogRepository)
        {
            _blogRepository = blogRepository;
        }


        [HttpPost("add")]

        public IActionResult AddBike([FromForm] BikeUploadDto dto)
        {
            try
            {
                _blogRepository.AddBike(dto);
                return Ok("Bike Add successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("search")]
        public IActionResult SearchBike(string query)
        {
            return Ok(_blogRepository.SearchBikes(query));

        }


        [HttpPut]
        public IActionResult UpdateBike(AddBike bike)
        {
            _blogRepository.UpdateBike(bike);
            return Ok();

        }

        [HttpGet]
        public IActionResult ViewBikeUsingId(int id)
        {
            var bike = _blogRepository.GetBikeById(id);
            return bike != null ? Ok(bike) : NotFound();
        }


        [HttpDelete]
        public IActionResult DeleteBike(int id)
        {
            try
            {
                _blogRepository.DeleteBike(id);
                return Ok();

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
           
        }


        [HttpGet]
        [Route("AllBikes")]
        public IActionResult ViewAllBikes()
        {
            return Ok(_blogRepository.GetAllBikes());
        }

    }
}

