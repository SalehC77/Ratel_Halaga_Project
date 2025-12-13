using System.Text.Json.Serialization;

namespace Ratel_Api.Features.Auth.AuthDto
{
    public class UserResponse
    {
        public int Id { get; set; }
        public string Email { get; set; }

        
        public string Token { get; set; }
        [JsonIgnore]
        public DateTime ExpireOn { get; set; }
        public string SelectedRole { get; set; }
    }
}
