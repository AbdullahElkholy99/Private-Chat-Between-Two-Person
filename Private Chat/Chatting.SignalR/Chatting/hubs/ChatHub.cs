using Chatting.Data;
using Chatting.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Chatting.hubs;

public class ChatHub : Hub
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _accessor;
    private readonly UserManager<User> _userManager;

    // Static dictionary to track online users
     private static Dictionary<string, string> OnlineUsers = new Dictionary<string, string>();
    public ChatHub(ApplicationDbContext context, IHttpContextAccessor accessor, UserManager<User> userManager)
    {
        _context = context;
        _accessor = accessor;
        _userManager = userManager;
    }

    public async Task sendmessage(string recipientId , string name , string message)
    {
        var senderId = _accessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (senderId == null || !OnlineUsers.ContainsKey(recipientId))
            return;

        var mess = new Message()
        {
            SenederId = Guid.Parse(senderId),
            recipientId = Guid.Parse(recipientId),
            Date = DateTime.Now,
            MessageText = message
        };
        _context.Messages.Add(mess);
        await _context.SaveChangesAsync();

        var senderName = _accessor.HttpContext.User.Identity.Name;

        var recipientConnectionId = OnlineUsers[recipientId];

        var senderConnectionId = OnlineUsers[senderId];

        // Send the message only to the selected recipient
        await Clients.Client(recipientConnectionId)
            .SendAsync("ReceiveMessage", name, message);
       await Clients.Client(senderConnectionId)
            .SendAsync("ReceiveMessage", name, message);
    }

    public override async Task OnConnectedAsync()
     {
        var userId = _accessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value;

        var conn = new UserConnection
        {
            ConnectionId = Context.ConnectionId,
            UserId = Guid.Parse(userId),
            ConnectedAt = DateTime.Now
        };

        _context.UserConnections.Add(conn);
        _context.SaveChanges();

        OnlineUsers[userId] = Context.ConnectionId;

        await Clients.All.SendAsync("UpdateUserList", OnlineUsers.Keys.ToList());
        
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        try
        {
            // Get the user ID from the claims
            var userId = _accessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId != null)
            {
                // Find the user by ID asynchronously
                var user = await _userManager.FindByIdAsync(userId);

                if (user != null)
                {
                    // Assuming UserConnection entity has a property UserId
                    var userConnections = _context.UserConnections.Where(uc => uc.UserId == user.Id).ToList();

                    // Remove the user's connections
                    if (userConnections.Any())
                    {
                        _context.UserConnections.RemoveRange(userConnections);
                        await _context.SaveChangesAsync();  // Use async for database operations
                    }

                    // Remove the user from the online list
                    if (OnlineUsers.ContainsKey(userId))
                    {
                        OnlineUsers.Remove(userId, out _);
                        // Broadcast the updated list of online users to all clients
                        await Clients.All.SendAsync("UpdateUserList", OnlineUsers.Keys.ToList());
                    }
                }
                else
                {
                    // Log that user was not found (with original exception details)
                    throw new Exception($"User with ID {userId} not found.");
                }
            }
            else
            {
                // Log that no user ID was found in claims
                throw new Exception("No user ID found in the claims.");
            }
        }
        catch (Exception ex)
        {
            // Log the exception for debugging
            throw new Exception("Error during OnDisconnectedAsync.", ex);  // Re-throw with the original exception
        }

        await base.OnDisconnectedAsync(exception);
    }

}
