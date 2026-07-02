using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoAPI.Models
{
    public class Baggage
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string FlightNumber { get; set; } = null!; 
        public double AllowedWeight { get; set; }
        public decimal PricePerKg { get; set; }
    }
}