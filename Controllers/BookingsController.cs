using HotelBookingAPI.Data;
using HotelBookingAPI.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace HotelBookingAPI.Controllers
{
    public class BookingsController : Controller
    {
        private readonly MongoDbContext _context;

        public BookingsController(MongoDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var bookings = _context.Bookings.Find(_ => true).ToList();
            return View(bookings);
        }

        public IActionResult Create()
        {
            var rooms = _context.Rooms.Find(r => r.IsAvailable).ToList();
            ViewBag.Rooms = rooms;
            return View();
        }

        [HttpPost]
        public IActionResult Create(string guestName, string roomId, DateTime checkin, DateTime checkout)
        {
            if (HttpContext.Session.GetString("role") != "FrontDesk")
                return Unauthorized("Only FrontDesk can create bookings");

            var booking = new Booking
            {
                GuestName = guestName,
                RoomId = roomId,
                CheckinDate = checkin,
                CheckOutDate = checkout,
                CreatedByUserId = HttpContext.Session.GetString("username")!
            };

            _context.Bookings.InsertOne(booking);

            // mark room unavailable
            var room = _context.Rooms.Find(r => r.RoomId == roomId).FirstOrDefault();
            if (room != null) { room.IsAvailable = false; _context.Rooms.ReplaceOne(r => r.RoomId == room.RoomId, room); }

            return RedirectToAction("Index");
        }

        public IActionResult Checkout(string id)
        {
            var booking = _context.Bookings.Find(b => b.BookingId == id).FirstOrDefault();
            if (booking != null)
            {
                var room = _context.Rooms.Find(r => r.RoomId == booking.RoomId).FirstOrDefault();
                if (room != null) { room.IsAvailable = true; _context.Rooms.ReplaceOne(r => r.RoomId == room.RoomId, room); }
                _context.Bookings.DeleteOne(b => b.BookingId == id);
            }
            return RedirectToAction("Index");
        }
    }
}
