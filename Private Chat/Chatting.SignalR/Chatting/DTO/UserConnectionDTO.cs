namespace Chatting.DTO;

public record UserConnectionDTO
{
   public string userId { get; set; }
   public string userName { get; set; }
   public DateTime? connectedAt { get; set; }

}
