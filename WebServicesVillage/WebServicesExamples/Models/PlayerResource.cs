using System.Text.Json.Serialization;

namespace WebServicesExamples.Models
{
    public class PlayerResource
    {
        [JsonInclude]
        public uint playerId = 0u;
        [JsonInclude]
        public uint resourceId = 0u;
        [JsonInclude]
        public int quantity = 0;
    }
}
