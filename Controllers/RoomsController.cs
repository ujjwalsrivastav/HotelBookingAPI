using HotelBookingAPI.Data;
using HotelBookingAPI.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace HotelBookingAPI.Controllers
{
    public class RoomsController : Controller
    {
        private readonly MongoDbContext _context;

        public RoomsController(MongoDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var rooms = _context.Rooms.Find(_ => true).ToList();
            return View(rooms);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(string roomNumber, string roomType, decimal price)
        {
            

            var room = new Room
            {
                RoomNumber = roomNumber,
                RoomType = roomType,
                PricePerNight = price,
                IsAvailable = true
               
            };

            _context.Rooms.InsertOne(room);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(string id)
        {
            // if (HttpContext.Session.GetString("role") != "HotelAdmin")
            //     return Unauthorized();

            _context.Rooms.DeleteOne(r => r.RoomId == id);
            return RedirectToAction("Index");
        }
    }
}
