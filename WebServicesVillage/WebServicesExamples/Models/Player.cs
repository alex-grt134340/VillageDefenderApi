using System.Text.Json.Serialization;

namespace WebServicesExamples.Models
{
    public class Player
    {
        [JsonInclude]
        public uint Id = 0u;

        [JsonInclude]
        public string Username = string.Empty;

        [JsonInclude]
        public string Password = string.Empty;
    }
}
