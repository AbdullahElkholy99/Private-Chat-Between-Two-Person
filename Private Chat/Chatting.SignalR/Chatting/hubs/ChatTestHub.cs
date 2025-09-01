using Chatting.Data;
using Chatting.Models;
using Chatting.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Chatting.hubs;

public class ChatTestHub : Hub
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _accessor;
    private readonly IUserConnectionService _userConnectionService;
    private readonly UserManager<User> _userManager;

    // Static dictionary to track online users
    private static Dictionary<string, (Guid UserGuid, string ConnectionId, string UserName)> OnlineUsers = new();
    public ChatTestHub(ApplicationDbContext context, IHttpContextAccessor accessor, UserManager<User> userManager, IUserConnectionService userConnectionService)
    {
        _context = context;
        _accessor = accessor;
        _userManager = userManager;
        _userConnectionService = userConnectionService;
    }

    public async Task sendmessage(string recipientId , string message)
    {
        var senderId = _accessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var senderName = _accessor.HttpContext.User.FindFirst(ClaimTypes.Name)?.Value;
       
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


        var recipientConnectionId = OnlineUsers[recipientId].Item2.ToString();

        var senderConnectionId = OnlineUsers[senderId].Item2.ToString();

        // Send the message only to the selected recipient
        await Clients.Client(recipientConnectionId)
            .SendAsync("ReceiveMessage", senderName, message, senderId);
        await Clients.Client(senderConnectionId)
            .SendAsync("ReceiveMessage", senderName, message, senderId);
    }

    public override async Task OnConnectedAsync()
     {
        var userId = _accessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userId == null)
            return;

        var userGuidId = Guid.Parse(userId);

       
        var userName = _accessor.HttpContext.User.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown";
        if (userName == null)
            return;

        var conn = new UserConnection
        {
            UserId = userGuidId,
            ConnectionId = Context.ConnectionId,
            UserName = userName,
            ConnectedAt = DateTime.Now
        };
        await _userConnectionService.CreateUserConnection(conn);

        OnlineUsers[userId] = (userGuidId, Context.ConnectionId, userName);

        IEnumerable<DTO.UserConnectionDTO>? onlineUserList =
            await _userConnectionService.GetAllUserConnection();

        Console.WriteLine("*********onlineUserList*****************");
        foreach (DTO.UserConnectionDTO item in onlineUserList)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine("***********************************");

        await Clients.All.SendAsync("UpdateUserList", onlineUserList);
      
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
                    //var userConnections =
                    //    _context.UserConnections
                    //    .Where(uc => uc.UserId == user.Id).ToList();

                    //// Remove the user's connections
                    //if (userConnections.Any())
                    //{
                    //    _context.UserConnections.RemoveRange(userConnections);
                    //    await _context.SaveChangesAsync();  // Use async for database operations
                    //}
                    //OOOOOOOORRRR
                    await _userConnectionService.DeleteUserConnection(user.Id);

                    var onlineUserList = await _userConnectionService.GetAllUserConnection();
                    await Clients.All.SendAsync("UpdateUserList", onlineUserList);

                    // Remove the user from the online list
                    if (OnlineUsers.ContainsKey(userId))
                    {
                        OnlineUsers.Remove(userId, out _);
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
