namespace SuperSearch.Models
{
    public class User
    {
        public int userId { get; set; }

        public string username { get; set; }

        public string email { get; set; }

       public string password { get; set; }

        public long phone_no { get; set; }

        public DateTime registerdate { get; set; }

        public string Isconfirm { get; set; }
    }
    public class LoginUserdata 
    {
    public string email { get; set; }
        public string password { get; set; }
}
    public class ConfirmUser
    {
        public string email { get; set; }
        public string isconfirm { get; set; }
    }
    public class FirstUserLogin 
    {
        public string email { get; set; }
        public string password { get; set; }
        public string newpass { get; set; }
    }
}
