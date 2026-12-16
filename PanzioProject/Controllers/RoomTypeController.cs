using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using PanzioProject.Data;
using PanzioProject.DTOs.RoomTypes;
using PanzioProject.Models;

namespace PanzioProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomTypeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoomTypeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/RoomType
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomTypeDTO>>> GetRoomTypes()
        {
            var roomTypes = await _context.RoomTypes
                .Select(x => new RoomTypeDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    Capacity = x.Capacity,
                    PricePerNight = x.PricePerNight,
                    Description = x.Description
                })
                .ToListAsync();

            return Ok(roomTypes);
        }

        // GET: api/RoomType/1
        [HttpGet("{id}")]
        public async Task<ActionResult<RoomTypeDTO>> GetRoomType(int id)
        {
            var roomType = await _context.RoomTypes
                .Where(x => x.Id == id)
                .Select(x => new RoomTypeDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    Capacity = x.Capacity,
                    PricePerNight = x.PricePerNight,
                    Description = x.Description
                })
                .FirstOrDefaultAsync();

            if (roomType == null)
                return NotFound();

            return Ok(roomType);
        }

        // POST: api/RoomType
        [HttpPost]
        public async Task<ActionResult<RoomTypeDTO>> CreateRoomType(
            CreateRoomTypeDTO dto)
        {
            var roomType = new RoomType
            {
                Name = dto.Name,
                Capacity = dto.Capacity,
                PricePerNight = dto.PricePerNight,
                Description = dto.Description
            };

            _context.RoomTypes.Add(roomType);
            await _context.SaveChangesAsync();

            var result = new RoomTypeDTO
            {
                Id = roomType.Id,
                Name = roomType.Name,
                Capacity = roomType.Capacity,
                PricePerNight = roomType.PricePerNight,
                Description = roomType.Description
            };

            return CreatedAtAction(
                nameof(GetRoomType),
                new { id = roomType.Id },
                result);
        }

        // PUT: api/RoomType/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoomType(
            int id, UpdateRoomTypeDTO dto)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);

            if (roomType == null)
                return NotFound();

            roomType.Name = dto.Name;
            roomType.Capacity = dto.Capacity;
            roomType.PricePerNight = dto.PricePerNight;
            roomType.Description = dto.Description;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/RoomType/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoomType(int id)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);

            if (roomType == null)
                return NotFound();

            _context.RoomTypes.Remove(roomType);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
