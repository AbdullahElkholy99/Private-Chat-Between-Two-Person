using Chatting.Data;
using Chatting.DTO;
using Chatting.Models;
using Microsoft.EntityFrameworkCore;

namespace Chatting.Services;

public class UserConnectionService : IUserConnectionService
{
    private readonly ApplicationDbContext _context;

    public UserConnectionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CreateUserConnection(UserConnection conn)
    {
        try
        {
            if (conn == null)
            {
                throw new ArgumentNullException(nameof(conn), "Connection cannot be null");
            }
            _context.UserConnections.Add(conn);
            await _context.SaveChangesAsync();

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.InnerException.Message);
        }



    }


    public async Task<IEnumerable<UserConnectionDTO>> GetAllUserConnection()
    {
        try
        {
            var userConnections =
                await _context.UserConnections.Distinct().Include(n => n.User).Distinct()
                .ToListAsync()
                ;

            if (userConnections == null || !userConnections.Any())
            {
                return Enumerable.Empty<UserConnectionDTO>();
            }

            var userToReturn = userConnections.Select(n => new UserConnectionDTO
            {
                userId = n.UserId.ToString(),
                userName = n.User?.UserName ?? "Unknown", // Null-safe access
                connectedAt = n.ConnectedAt
            })
                .Distinct()

                .ToList();

            return userToReturn;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.InnerException?.Message ?? ex.Message);
        }
    }




    public async Task DeleteUserConnection(Guid userId)
    {
        try
        {
            var userConnections =
                       _context.UserConnections
                       .Where(uc => uc.UserId == userId).ToList();

            // Remove the user's connections
            if (userConnections.Any())
            {
                _context.UserConnections.RemoveRange(userConnections);
                await _context.SaveChangesAsync();  // Use async for database operations
            }
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.InnerException.Message);
        }


    }

}
