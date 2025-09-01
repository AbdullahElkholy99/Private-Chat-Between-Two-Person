using Chatting.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Chatting.Controllers;


[Authorize]
public class ChatController : Controller
{
    private readonly ApplicationDbContext _context;

    public ChatController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetMessageHistory(string userId)
    {
        var currentUserId = User.FindFirst(type: ClaimTypes.NameIdentifier)?.Value;

        if (currentUserId == null)
            return Unauthorized();

        var currentGuid = Guid.Parse(currentUserId);
        var userGuidId = Guid.Parse(userId);    
        var messages = 
            _context.Messages
            .Where(m =>
                (m.SenederId == currentGuid && m.recipientId == userGuidId) ||
                (m.SenederId == userGuidId && m.recipientId == currentGuid))
            .OrderBy(m => m.Date)
            .Select(m => new
            {
                senderId = m.SenederId.ToString(),
                message = m.MessageText,
                date = m.Date
            })
            .ToList();

        return Json(messages);
    }
    public IActionResult Index()
    {
        return View();
    }
    public IActionResult Test()
    {
        return View();
    }
    
    public IActionResult Test1()
    {
        return View();
    }
}
