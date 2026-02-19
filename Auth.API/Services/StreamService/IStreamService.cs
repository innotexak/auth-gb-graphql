using Auth.API.Services.DmService;
using StreamChat.Models;

namespace Auth.API.Services.StreamService
{
    public interface IStreamService
    {
        Task<InitMemberResponse> CreateOrUpdateUserAsync(Guid userId, string name, string role);
        string GenerateUserToken(Guid userId);
        Task<string> CreateDirectChannelAsync(Guid user1, Guid user2);
        Task<string> CreateGroupChannelAsync(string groupName, Guid creatorId, List<Guid> members);
        Task<Message> SendMessageAsync(string channelId, Guid senderId, string message);
        Task<IEnumerable<Message>> GetChannelMessagesAsync(string channelId, int limit = 50);
        Task AddUsersToGroupAsync(string channelId, List<Guid> newMembers);
    }
}
