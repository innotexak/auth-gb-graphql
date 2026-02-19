
using Auth.API.Services.DmService;
using StreamChat.Clients;
using StreamChat.Models;

namespace Auth.API.Services.StreamService
{
    public class StreamService : IStreamService
    {
        private readonly IStreamClientFactory _factory;
        private readonly ILogger<StreamService> _logger;
        private const string ChannelType = "messaging";

        public StreamService(
            IStreamClientFactory factory, 
            ILogger<StreamService> logger

            )
            {
                _factory = factory;
                _logger = logger;
            }

        public async Task<InitMemberResponse> CreateOrUpdateUserAsync(Guid userId, string name, string? role)
        {
            var userClient = _factory.GetUserClient();
             await userClient.UpsertAsync(new UserRequest
            {
                Id = userId.ToString(),
                Name = name,
                Role   = role,
                
            });

            return new InitMemberResponse
            {
                UserId = userId.ToString(),
                UserName = name,
                Role = role
            };

        }

        public string GenerateUserToken(Guid userId)
        {
            var userClient = _factory.GetUserClient();
            return userClient.CreateToken(userId.ToString());
        }


        public async Task<string> CreateDirectChannelAsync(Guid user1, Guid user2)
        {
            var channelClient = _factory.GetChannelClient();
            var members = new List<string> { user1.ToString(), user2.ToString() }
                .OrderBy(id => id).ToArray();
            var response = await channelClient.GetOrCreateAsync(ChannelType, null, user1.ToString(), members);
            return response.Channel.Id;
        }

        public async Task<string> CreateGroupChannelAsync(string groupName, Guid creatorId, List<Guid> members)
        {
            var channelClient = _factory.GetChannelClient();
            var channelId = Guid.NewGuid().ToString();

            var channelData = new ChannelRequest
            {
                CreatedBy = new UserRequest { Id = creatorId.ToString() }
            };

            channelData.SetData("name", groupName);

            var request = new ChannelGetRequest
            {
                Data = channelData,
                Watch = false,
                State = true
            };

            var response = await channelClient.GetOrCreateAsync(ChannelType, channelId, request);

            if (members != null && members.Any())
            {
                await AddUsersToGroupAsync(response.Channel.Id, members);
            }

            return response.Channel.Id;
        }

        public async Task<Message> SendMessageAsync(string channelId, Guid senderId, string message)
        {
            var messageClient = _factory.GetMessageClient();
            var response = await messageClient.SendMessageAsync(ChannelType, channelId, senderId.ToString(), message);
            return response.Message;
        }

        public async Task<IEnumerable<Message>> GetChannelMessagesAsync(string channelId, int limit = 50)
        {
            var channelClient = _factory.GetChannelClient();
            var request = new ChannelGetRequest
            {
                MessagesPagination = new MessagePaginationParams { Limit = limit },
                State = true,
                Watch = false
            };
            var response = await channelClient.GetOrCreateAsync(ChannelType, channelId, request);
            return response.Messages;
        }

        public async Task AddUsersToGroupAsync(string channelId, List<Guid> newMembers)
        {
            var channelClient = _factory.GetChannelClient();
            var memberIds = newMembers.Select(x => x.ToString()).ToArray();

            await channelClient.AddMembersAsync(ChannelType, channelId, memberIds);
        }
    }
}