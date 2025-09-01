using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Chatting.ViewModels;
using Chatting.Models;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.OAuth;
using System.IdentityModel.Tokens.Jwt;
using System.Data;
using System.Threading.Tasks;

namespace Chatting.Controllers;


public class AccountController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;

    public AccountController(UserManager<User> userManager, SignInManager<User> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new User { UserName = model.UserName, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Sign in the user
                await _signInManager.SignInAsync(user, isPersistent: false);

                // Store the email and ID in a cookie
                var cookieOptions = new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddDays(30), // Set cookie expiration (30 days)
                    HttpOnly = true, // Ensures cookie is only accessible via the server (not JavaScript)
                    SameSite = SameSiteMode.Strict // CSRF protection
                };

                // Store the user's email and ID as a single cookie (you can serialize them as a JSON string)
                var userCookieValue = new
                {
                    user.Email,
                    user.Id
                };

                // Convert the object to a JSON string for easy storage
                var cookieValue = JsonConvert.SerializeObject(userCookieValue);

                // Append the cookie with user data
                HttpContext.Response.Cookies.Append("UserInfo", cookieValue, cookieOptions);

                return RedirectToAction("Test1", "Chat");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }
        return View(model);
    }


    [HttpGet]
    public IActionResult Login() => View();

    #region Old Login
    //[HttpPost]
    //public async Task<IActionResult> Login(LoginViewModel model)
    //{
    //    if (ModelState.IsValid)
    //    {
    //        var user = await _userManager.FindByEmailAsync(model.Email);

    //        if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
    //        {
    //            // Set cookies for the user's ID and email after successful login
    //            var claims = new List<Claim>
    //            {
    //                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
    //                new Claim(ClaimTypes.Email, user.Email),
    //                new Claim(ClaimTypes.Name, user.FullName)
    //            };

    //            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    //            var authProperties = new AuthenticationProperties
    //            {
    //                IsPersistent = false,  // Set to true if you want the cookie to persist across sessions
    //                ExpiresUtc = DateTime.UtcNow.AddMinutes(30) // Set cookie expiration time
    //            };

    //            // Create the cookie
    //            await _signInManager.SignInAsync(user, authProperties);

    //            // Optional: Set cookies manually (if you need to do additional customizations)
    //            Response.Cookies.Append("UserId", user.Id.ToString(), new CookieOptions { Expires = DateTimeOffset.UtcNow.AddMinutes(30) });
    //            Response.Cookies.Append("UserEmail", user.Email, new CookieOptions { Expires = DateTimeOffset.UtcNow.AddMinutes(30) });
    //            Response.Cookies.Append("FullName", user.FullName, new CookieOptions { Expires = DateTimeOffset.UtcNow.AddMinutes(30) });

    //            return RedirectToAction("Test1", "Chat");
    //        }

    //        ModelState.AddModelError("", "Invalid login attempt.");
    //    }
    //    return View(model);
    //} 
    #endregion

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        Console.WriteLine("🔍 Login POST hit");

        if (!ModelState.IsValid)
            return View(model);

        // Use FormUrlEncodedContent for [FromForm] compatibility
        var formData = new Dictionary<string, string>
        {
            { "Email", model.Email },
            { "Password", model.Password }
        };

        var content = new FormUrlEncodedContent(formData);

        using var client = new HttpClient();
        var response = await client.PostAsync("https://physiocareapp.runasp.net/api/v1/Account/login", content);
        var result = await response.Content.ReadAsStringAsync();

        Console.WriteLine("🔍 Login POST response received");
        Console.WriteLine($"✅ Status: {response.StatusCode}");
        Console.WriteLine($"📦 Body: {result}");

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Invalid login attempt.");
            return View(model);
        }

        // Parse the token response
        var tokenData = System.Text.Json.JsonSerializer
            .Deserialize<LoginApiResponse>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Save access token to session
        HttpContext.Session.SetString("AccessToken", tokenData.AccessToken);

        // Parse JWT to extract claims
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(tokenData.AccessToken);


        // Build user claims
        // Extract claims
        var name = jwtToken.Claims.FirstOrDefault(c =>
            c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value;

        var userId = jwtToken.Claims.FirstOrDefault(c =>
            c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;

        var email = jwtToken.Claims.FirstOrDefault(c =>
            c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value;

        var role = jwtToken.Claims.FirstOrDefault(c =>
            c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, name ?? ""),
            new Claim(ClaimTypes.Email, email ?? ""),
            new Claim("AccessToken", tokenData.AccessToken), // optional
            new Claim(ClaimTypes.Role, role)
        };

        var identity = new ClaimsIdentity(claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        // Sign in the user
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
        {
            IsPersistent = true, // optional: true if you want the login to persist
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
        });

        //------------------


        if (!string.IsNullOrEmpty(email))
        {
            Response.Cookies.Append("Email", email, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                Secure = true
            });
        }
        if (!string.IsNullOrEmpty(role))
        {
            Response.Cookies.Append("Role", role, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                Secure = true
            });
        }
        if (!string.IsNullOrEmpty(userId))
        {
            Response.Cookies.Append("UserId", userId, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                Secure = true
            });
        }
        if (!string.IsNullOrEmpty(name))
        {
            Response.Cookies.Append("FullName", name, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                Secure = true
            });
        }


         return RedirectToAction("Test1", "Chat");
    }
    [HttpGet]
    public async Task<IActionResult> GetUserImage()
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (currentUserId == null)
            return Unauthorized();

        using var client = new HttpClient();
        var response =
            await client
            .GetAsync($"https://physiocareapp.runasp.net/api/v1/Admins/get-all-basic-info-users-by-role?role={role}");
      
        var result = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return BadRequest("Failed to fetch user data from API");
        }
        Console.WriteLine(result); // 👈 Keep this

        var Data = System.Text.Json.JsonSerializer
            .Deserialize<IEnumerable<UserInfoApiResponse>>(result, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        var user = Data.Where(u => u.Id.ToString().Equals(currentUserId)).FirstOrDefault();
        if (Data == null || string.IsNullOrEmpty(user.FileName))
        {
            return NotFound("User image not found");
        }
        Console.WriteLine("filename : "+ user.FileName); // 👈 Keep this

        // Return only the filename or a full URL if needed
        return Json(new { fileName = user.FileName, role= role });
    }


    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login", "Account");
    }
}

