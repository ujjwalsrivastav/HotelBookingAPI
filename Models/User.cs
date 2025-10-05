using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HotelBookingAPI.Models
{
    public enum UserRole { HotelAdmin, FrontDesk }

    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public UserRole Role { get; set; }
    }
}
