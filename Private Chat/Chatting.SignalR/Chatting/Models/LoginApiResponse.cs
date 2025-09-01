namespace Chatting.Models;
public class LoginApiResponse
{
    public string RefreshToken { get; set; }
    public string AccessToken { get; set; }
}
//public class LoginViewModel
//{
//    public string Email { get; set; }
//    public string Password { get; set; }
//}
public class UserInfoApiResponse
{
    public Guid Id { get; set; }
    public string IdProtected { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }
    public string FileName { get; set; }
}

