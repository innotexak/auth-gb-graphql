namespace Auth.API.Services.DmService
{
    public partial class DmDTOs
    {
        public class TypingEvent
        {
            public Guid ConversationId { get; set; }
            public Guid UserId { get; set; }
            public bool IsTyping { get; set; }
        }



    }
}
