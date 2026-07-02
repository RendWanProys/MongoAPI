using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoAPI.Models
{
    public class Registration
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string PassengerName { get; set; } = null!;
        public string FlightNumber { get; set; } = null!;
        public decimal PricePerKg { get; set; }
        public double TotalWeight { get; set; }
        public decimal TotalPayment { get; set; }
    }
}