using System.Numerics;
using System.Text.Json.Serialization;

namespace WebService.Models
{
    public class Village
    {
        [JsonInclude]
        public int Id;

        [JsonInclude]
        public int IdPlayer;

        [JsonInclude]
        public string Name = "";
    }
}
