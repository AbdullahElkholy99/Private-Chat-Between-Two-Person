using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chatting.Models;

public class User : IdentityUser<Guid>
{
    public string? IdProtected { get; set; }
    public string? FullName { get; set; }

    [NotMapped]
    public IFormFile? image { get; set; }

    public string? FileName { get; set; }

    [EmailAddress]
    public override string Email { get; set; }
    public string Address { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }

    public ICollection<UserConnection> Connections { get; set; } = new List<UserConnection>();

}