using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SuperSearch.Models;

namespace SuperSearch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
       private readonly SaveSearchHistory _history; 
        public SearchController(SaveSearchHistory history)
        {
            _history = history;
        }
       

        [HttpPost("save-search")]
        public IActionResult SaveSearch([FromBody] SearchHistory searchHistory)
        {
            try
            {
               

                _history.SaveSearch(searchHistory);
                
                return Ok(new { message = "Search saved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }

        [HttpGet("search-history/{userId}")]
        public IActionResult GetSearchHistory(int userId)
        {
            try
            {
                var history = _history.GetSearchHistory(userId);
                return Ok(history);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet]
        [Route("AllUserHistory")]
        public IActionResult GetAllUsersHistory()
        {
            try
            {
                var history = _history.GetUsersSearchHistory();
                return Ok(history);
            }
            catch (Exception e) 
            {
                 return BadRequest(e);
            }
        }
    }
}
