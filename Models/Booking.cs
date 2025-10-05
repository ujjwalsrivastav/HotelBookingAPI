using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HotelBookingAPI.Models
{
    public class Booking
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? BookingId { get; set; }

        public string GuestName { get; set; } = null!;
        public DateTime CheckinDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string RoomId { get; set; } = null!;

        [BsonRepresentation(BsonType.ObjectId)]
        public string CreatedByUserId { get; set; } = null!;
    }
}
