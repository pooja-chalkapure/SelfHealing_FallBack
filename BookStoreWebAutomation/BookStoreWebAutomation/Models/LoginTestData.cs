namespace BookStoreWebAutomation.Models
{
    public class LoginData
    {
        public string username { get; set; }
        public string password { get; set; }
    }

    public class LoginTestData
    {
        public LoginData validLogin { get; set; }
        public LoginData invalidLogin { get; set; }
    }
}