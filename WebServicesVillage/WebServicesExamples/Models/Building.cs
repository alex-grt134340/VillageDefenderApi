using System.Text.Json.Serialization;

namespace WebService.Models
{
    public enum BatType
    {
        None = -1,
        House = 0,
        Shop = 1,
        Defense = 2,
        Forge = 3,
        Chapel = 4
    }

    public class Building
    {
        [JsonInclude]
        public int Id;

        [JsonInclude]
        public int IdVillage;

        [JsonInclude]
        public BatType Type;

        [JsonInclude]
        public int hp;

        [JsonInclude]
        public int positionX;

        [JsonInclude]
        public int positionY;
    }
}
