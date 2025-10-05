using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HotelBookingAPI.Models
{
    public class Room
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? RoomId { get; set; }

        public string RoomNumber { get; set; } = null!;
        public string RoomType { get; set; } = null!;
        public decimal PricePerNight { get; set; }
        public bool IsAvailable { get; set; } = true;
         [BsonElement("status")]
        public string Status { get; set; } = "available"; // available, booked, occupied, maintenance, cleaning, checkout
    }
}
