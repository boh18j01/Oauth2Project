namespace WebApplication2.Model
{
    public class AuthModel
    {

        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Token { get; set; }
        public DateTime TokenExpiration { get; set; }
        public bool IsAuthenticated { get; set; }
        public string Message { get; set; }
      
    }
}
