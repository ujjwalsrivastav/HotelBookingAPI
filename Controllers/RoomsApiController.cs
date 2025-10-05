using HotelBookingAPI.Data;
using HotelBookingAPI.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace HotelBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsApiController : ControllerBase
    {
        private readonly MongoDbContext _context;

        public RoomsApiController(MongoDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoom(Room room)
        {
            await _context.Rooms.InsertOneAsync(room);
            return Ok(room);
        }

        [HttpGet]
        public async Task<IActionResult> GetRooms()
        {
            var rooms = await _context.Rooms.Find(_ => true).ToListAsync();
            return Ok(rooms);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(string id, Room room)
        {
            room.RoomId = id;
            await _context.Rooms.ReplaceOneAsync(r => r.RoomId == id, room);
            return Ok(room);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(string id)
        {
            await _context.Rooms.DeleteOneAsync(r => r.RoomId == id);
            return Ok();
        }
    }
}
