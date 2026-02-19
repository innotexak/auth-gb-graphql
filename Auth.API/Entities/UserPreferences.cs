using Auth.API.Enums;
using System.ComponentModel.DataAnnotations;


namespace Auth.API.Entities
{
    public class UserPreferences
    {
        public Guid Id { get; set; }
        public required Guid UserId { get; set; }
        public User? User { get; set; }
        [Required]
        public ProfileVisibilityEnum ProfileVisibility { get; set; } = ProfileVisibilityEnum.Public;
        
        [Required]
        public bool EmailNotification { get; set; } = true;
    }
}
