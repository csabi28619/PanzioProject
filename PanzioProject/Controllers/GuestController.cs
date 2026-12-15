using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProject.Data;
using PanzioProject.DTOs.Guests;
using PanzioProject.Models;

namespace PanzioProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuestController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GuestController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Guest
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GuestDTO>>> GetGuests()
        {
            var guests = await _context.Guests
                .Select(x => new GuestDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    Phone = x.Phone,
                    RegisteredAt = x.RegisteredAt
                })
                .ToListAsync();

            return Ok(guests);
        }

        // GET: api/Guest/1
        [HttpGet("{id}")]
        public async Task<ActionResult<GuestDTO>> GetGuest(int id)
        {
            var guest = await _context.Guests
                .Where(x => x.Id == id)
                .Select(x => new GuestDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    Phone = x.Phone,
                    RegisteredAt = x.RegisteredAt
                })
                .FirstOrDefaultAsync();

            if (guest == null)
                return NotFound();

            return Ok(guest);
        }

        // GET: api/Guest/by-email/pelda@email.hu
        [HttpGet("by-email/{email}")]
        public async Task<ActionResult<GuestDTO>> GetGuestByEmail(string email)
        {
            var guest = await _context.Guests
                .Where(x => x.Email == email)
                .Select(x => new GuestDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    Phone = x.Phone,
                    RegisteredAt = x.RegisteredAt
                })
                .FirstOrDefaultAsync();

            if (guest == null)
                return NotFound("Nem található vendég ezzel az e-mail-címmel.");

            return Ok(guest);
        }

        // GET: api/Guest/search?name=Kovács
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<GuestDTO>>> SearchGuests(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("A keresési név megadása kötelező.");

            var guests = await _context.Guests
                .Where(x => x.Name.Contains(name))
                .Select(x => new GuestDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    Phone = x.Phone,
                    RegisteredAt = x.RegisteredAt
                })
                .ToListAsync();

            return Ok(guests);
        }

        // POST: api/Guest
        [HttpPost]
        public async Task<ActionResult<GuestDTO>> CreateGuest(
            CreateGuestDTO dto)
        {
            var emailExists = await _context.Guests
                .AnyAsync(x => x.Email == dto.Email);

            if (emailExists)
                return BadRequest("Ez az e-mail-cím már regisztrálva van.");

            var guest = new Guest
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                RegisteredAt = DateTime.UtcNow
            };

            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();

            var result = new GuestDTO
            {
                Id = guest.Id,
                Name = guest.Name,
                Email = guest.Email,
                Phone = guest.Phone,
                RegisteredAt = guest.RegisteredAt
            };

            return CreatedAtAction(
                nameof(GetGuest),
                new { id = guest.Id },
                result);
        }

        // PUT: api/Guest/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGuest(
            int id, UpdateGuestDTO dto)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
                return NotFound();

            var emailExists = await _context.Guests
                .AnyAsync(x => x.Email == dto.Email && x.Id != id);

            if (emailExists)
                return BadRequest("Ez az e-mail-cím már használatban van.");

            guest.Name = dto.Name;
            guest.Email = dto.Email;
            guest.Phone = dto.Phone;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Guest/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
                return NotFound();

            var hasBookings = await _context.Bookings
                .AnyAsync(x => x.GuestId == id);

            if (hasBookings)
                return Conflict("A vendéghez tartozik foglalás, ezért nem törölhető.");

            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}