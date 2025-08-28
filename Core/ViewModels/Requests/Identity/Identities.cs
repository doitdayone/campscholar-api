using System.Text.Json.Serialization;

namespace Core.ViewModels.Requests.Identity
{
    public class Identities
    {
        [JsonPropertyName("google.com")]
        public List<string> Google { get; set; }

        [JsonPropertyName("email")]
        public List<string> Email { get; set; }
    }
}
