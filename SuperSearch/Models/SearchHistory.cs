namespace SuperSearch.Models
{
    public class SearchHistory
    {
        public int SearchId { get; set; }
        public string SearchDesc { get; set; }
        public int? UserId { get; set; }
        public DateTime SearchDate { get; set; }
    }
}
