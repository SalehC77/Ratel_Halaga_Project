using System.Text.Json.Serialization;

namespace Ratel_Api.Dto.Auth
{
    public class UserResponse
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public IList<string> Role { get; set; }
        
        public string Token { get; set; }
        [JsonIgnore]
        public DateTime ExpireOn { get; set; }
        public string SelectedRole { get; set; }
    }
}
