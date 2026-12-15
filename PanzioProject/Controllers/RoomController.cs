using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProject.Data;
using PanzioProject.DTOs.Rooms;
using PanzioProject.Models;

namespace PanzioProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoomController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Room
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomDTO>>> GetRooms()
        {
            var rooms = await _context.Rooms
                .Select(x => new RoomDTO
                {
                    Id = x.Id,
                    Number = x.Number,
                    Floor = x.Floor,
                    RoomTypeId = x.RoomTypeId,
                    RoomTypeName = x.RoomType.Name,
                    IsActive = x.IsActive
                })
                .ToListAsync();

            return Ok(rooms);
        }

        // GET: api/Room/1
        [HttpGet("{id}")]
        public async Task<ActionResult<RoomDTO>> GetRoom(int id)
        {
            var room = await _context.Rooms
                .Where(x => x.Id == id)
                .Select(x => new RoomDTO
                {
                    Id = x.Id,
                    Number = x.Number,
                    Floor = x.Floor,
                    RoomTypeId = x.RoomTypeId,
                    RoomTypeName = x.RoomType.Name,
                    IsActive = x.IsActive
                })
                .FirstOrDefaultAsync();

            if (room == null)
                return NotFound();

            return Ok(room);
        }

        // GET: api/Room/by-floor/2
        [HttpGet("by-floor/{floor}")]
        public async Task<ActionResult<IEnumerable<RoomDTO>>> GetRoomsByFloor(int floor)
        {
            var rooms = await _context.Rooms
                .Where(x => x.Floor == floor)
                .Select(x => new RoomDTO
                {
                    Id = x.Id,
                    Number = x.Number,
                    Floor = x.Floor,
                    RoomTypeId = x.RoomTypeId,
                    RoomTypeName = x.RoomType.Name,
                    IsActive = x.IsActive
                })
                .ToListAsync();

            return Ok(rooms);
        }

        // GET: api/Room/active
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<RoomDTO>>> GetActiveRooms()
        {
            var rooms = await _context.Rooms
                .Where(x => x.IsActive)
                .Select(x => new RoomDTO
                {
                    Id = x.Id,
                    Number = x.Number,
                    Floor = x.Floor,
                    RoomTypeId = x.RoomTypeId,
                    RoomTypeName = x.RoomType.Name,
                    IsActive = x.IsActive
                })
                .ToListAsync();

            return Ok(rooms);
        }

        // GET: api/Room/by-room-type/1
        [HttpGet("by-room-type/{roomTypeId}")]
        public async Task<ActionResult<IEnumerable<RoomDTO>>> GetRoomsByRoomType(int roomTypeId)
        {
            var roomTypeExists = await _context.RoomTypes
                .AnyAsync(x => x.Id == roomTypeId);

            if (!roomTypeExists)
                return NotFound("A megadott szobatípus nem található.");

            var rooms = await _context.Rooms
                .Where(x => x.RoomTypeId == roomTypeId)
                .Select(x => new RoomDTO
                {
                    Id = x.Id,
                    Number = x.Number,
                    Floor = x.Floor,
                    RoomTypeId = x.RoomTypeId,
                    RoomTypeName = x.RoomType.Name,
                    IsActive = x.IsActive
                })
                .ToListAsync();

            return Ok(rooms);
        }

        // POST: api/Room
        [HttpPost]
        public async Task<ActionResult<RoomDTO>> CreateRoom(
            CreateRoomDTO dto)
        {
            var roomTypeExists = await _context.RoomTypes
                .AnyAsync(x => x.Id == dto.RoomTypeId);

            if (!roomTypeExists)
                return BadRequest("A megadott szobatípus nem létezik.");

            var room = new Room
            {
                Number = dto.Number,
                Floor = dto.Floor,
                RoomTypeId = dto.RoomTypeId,
                IsActive = dto.IsActive
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            var result = await _context.Rooms
                .Where(x => x.Id == room.Id)
                .Select(x => new RoomDTO
                {
                    Id = x.Id,
                    Number = x.Number,
                    Floor = x.Floor,
                    RoomTypeId = x.RoomTypeId,
                    RoomTypeName = x.RoomType.Name,
                    IsActive = x.IsActive
                })
                .FirstAsync();

            return CreatedAtAction(
                nameof(GetRoom),
                new { id = room.Id },
                result);
        }

        // PUT: api/Room/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(
            int id, UpdateRoomDTO dto)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound();

            var roomTypeExists = await _context.RoomTypes
                .AnyAsync(x => x.Id == dto.RoomTypeId);

            if (!roomTypeExists)
                return BadRequest("A megadott szobatípus nem létezik.");

            room.Number = dto.Number;
            room.Floor = dto.Floor;
            room.RoomTypeId = dto.RoomTypeId;
            room.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Room/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound();

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
