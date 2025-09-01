using Chatting.DTO;
using Chatting.Models;

namespace Chatting.Services;


public interface IUserConnectionService
{
    Task CreateUserConnection(UserConnection conn);
    Task<IEnumerable<UserConnectionDTO>> GetAllUserConnection();

    Task DeleteUserConnection(Guid userId);
}
