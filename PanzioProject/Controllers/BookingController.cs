using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProject.Data;
using PanzioProject.DTOs.Bookings;
using PanzioProject.Models;

namespace PanzioProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<BookingPageDTO>> GetBookings(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? status,
        [FromQuery] string? guestName,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string sortBy = "checkIn",
        [FromQuery] string sortDirection = "asc")
    {
        if (pageNumber < 1 || pageSize is < 1 or > 100)
            return BadRequest("Page number must be positive and page size must be between 1 and 100.");
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            return BadRequest("The from date must not be after the to date.");
        if (!new[] { "checkIn", "createdAt", "totalPrice" }.Contains(sortBy, StringComparer.OrdinalIgnoreCase) ||
            !new[] { "asc", "desc" }.Contains(sortDirection, StringComparer.OrdinalIgnoreCase))
            return BadRequest("Unsupported sorting option.");

        var query = _context.Bookings.AsNoTracking().AsQueryable();
        if (from.HasValue)
            query = query.Where(x => x.CheckIn >= from.Value.Date);
        if (to.HasValue)
            query = query.Where(x => x.CheckIn < to.Value.Date.AddDays(1));
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status);
        if (!string.IsNullOrWhiteSpace(guestName))
            query = query.Where(x => x.Guest.Name.Contains(guestName));

        var totalCount = await query.CountAsync();
        var descending = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy.ToLowerInvariant(), descending) switch
        {
            ("createdat", false) => query.OrderBy(x => x.CreatedAt),
            ("createdat", true) => query.OrderByDescending(x => x.CreatedAt),
            ("totalprice", false) => query.OrderBy(x => x.TotalPrice),
            ("totalprice", true) => query.OrderByDescending(x => x.TotalPrice),
            ("checkin", true) => query.OrderByDescending(x => x.CheckIn),
            _ => query.OrderBy(x => x.CheckIn)
        };

        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(ToBookingDTO())
            .ToListAsync();

        return Ok(new BookingPageDTO
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingDTO>> GetBooking(int id)
    {
        var booking = await _context.Bookings.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(ToBookingDTO())
            .FirstOrDefaultAsync();
        return booking == null ? NotFound() : Ok(booking);
    }

    [HttpGet("available-rooms")]
    public async Task<ActionResult<IEnumerable<AvailableRoomDTO>>> GetAvailableRooms(
        [FromQuery] DateTime checkIn,
        [FromQuery] DateTime checkOut,
        [FromQuery] int numberOfGuests)
    {
        checkIn = checkIn.Date;
        checkOut = checkOut.Date;
        if (checkOut <= checkIn || numberOfGuests is < 1 or > 10)
            return BadRequest("Provide a valid date range and a guest count between 1 and 10.");

        var rooms = await _context.Rooms.AsNoTracking()
            .Where(room => room.IsActive && room.RoomType.Capacity >= numberOfGuests)
            .Where(room => !room.Bookings.Any(booking =>
                booking.Status != BookingStatuses.Cancelled &&
                booking.CheckIn < checkOut && booking.CheckOut > checkIn))
            .OrderBy(room => room.Number)
            .Select(room => new AvailableRoomDTO
            {
                Id = room.Id,
                Number = room.Number,
                Floor = room.Floor,
                RoomTypeName = room.RoomType.Name,
                Capacity = room.RoomType.Capacity,
                PricePerNight = room.RoomType.PricePerNight
            })
            .ToListAsync();

        return Ok(rooms);
    }

    [HttpPost]
    public async Task<ActionResult<BookingDTO>> CreateBooking(CreateBookingDTO dto)
    {
        var validation = await ValidateBookingAsync(dto.GuestId, dto.RoomId, dto.CheckIn, dto.CheckOut, dto.NumberOfGuests);
        if (validation.Error != null)
            return validation.Error;

        var booking = new Booking
        {
            GuestId = dto.GuestId,
            RoomId = dto.RoomId,
            CheckIn = dto.CheckIn.Date,
            CheckOut = dto.CheckOut.Date,
            NumberOfGuests = dto.NumberOfGuests,
            Status = BookingStatuses.Pending,
            TotalPrice = (dto.CheckOut.Date - dto.CheckIn.Date).Days * validation.Room!.RoomType.PricePerNight
        };
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        var result = await _context.Bookings.AsNoTracking().Where(x => x.Id == booking.Id)
            .Select(ToBookingDTO()).FirstAsync();
        return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBooking(int id, UpdateBookingDTO dto)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
            return NotFound();
        if (booking.Status is BookingStatuses.CheckedIn or BookingStatuses.CheckedOut or BookingStatuses.Cancelled)
            return Conflict("This booking can no longer be edited.");

        var validation = await ValidateBookingAsync(dto.GuestId, dto.RoomId, dto.CheckIn, dto.CheckOut, dto.NumberOfGuests, id);
        if (validation.Error != null)
            return validation.Error;

        booking.GuestId = dto.GuestId;
        booking.RoomId = dto.RoomId;
        booking.CheckIn = dto.CheckIn.Date;
        booking.CheckOut = dto.CheckOut.Date;
        booking.NumberOfGuests = dto.NumberOfGuests;
        booking.TotalPrice = (dto.CheckOut.Date - dto.CheckIn.Date).Days * validation.Room!.RoomType.PricePerNight;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, UpdateBookingStatusDTO dto)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
            return NotFound();
        if (!BookingStatuses.IsAllowedTransition(booking.Status, dto.Status))
            return Conflict($"Status transition from '{booking.Status}' to '{dto.Status}' is not allowed.");
        if (dto.Status == BookingStatuses.Cancelled && booking.CheckIn.Date <= DateTime.Today)
            return Conflict("A booking can only be cancelled before its check-in date.");

        if (dto.Status == BookingStatuses.CheckedIn && booking.CheckIn.Date > DateTime.Today)
            return Conflict("A booking cannot be checked in before its check-in date.");
        if (dto.Status == BookingStatuses.CheckedOut && booking.CheckOut.Date > DateTime.Today)
            return Conflict("A booking cannot be checked out before its check-out date.");

        booking.Status = dto.Status;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
            return NotFound();
        if (booking.CheckIn.Date <= DateTime.Today)
            return Conflict("A booking can only be cancelled before its check-in date.");
        if (!BookingStatuses.IsAllowedTransition(booking.Status, BookingStatuses.Cancelled))
            return Conflict("This booking cannot be cancelled in its current status.");

        booking.Status = BookingStatuses.Cancelled;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
            return NotFound();
        if (await _context.Reviews.AnyAsync(x => x.BookingId == id))
            return Conflict("A booking with a review cannot be deleted.");

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private async Task<(Room? Room, ActionResult? Error)> ValidateBookingAsync(
        int guestId, int roomId, DateTime checkIn, DateTime checkOut, int numberOfGuests, int? bookingId = null)
    {
        checkIn = checkIn.Date;
        checkOut = checkOut.Date;
        if (checkOut <= checkIn)
            return (null, BadRequest("Check-out must be after check-in."));
        if (numberOfGuests is < 1 or > 10)
            return (null, BadRequest("Number of guests must be between 1 and 10."));
        if (!await _context.Guests.AnyAsync(x => x.Id == guestId))
            return (null, BadRequest("The specified guest does not exist."));

        var room = await _context.Rooms.Include(x => x.RoomType).FirstOrDefaultAsync(x => x.Id == roomId);
        if (room == null)
            return (null, BadRequest("The specified room does not exist."));
        if (!room.IsActive)
            return (null, Conflict("Bookings can only be made for active rooms."));
        if (numberOfGuests > room.RoomType.Capacity)
            return (null, BadRequest("The room does not have sufficient capacity."));

        var hasConflict = await _context.Bookings.AnyAsync(x =>
            x.RoomId == roomId && x.Id != bookingId && x.Status != BookingStatuses.Cancelled &&
            x.CheckIn < checkOut && x.CheckOut > checkIn);
        if (hasConflict)
            return (null, Conflict("The room is already booked for part of the selected period."));

        return (room, null);
    }

    private static System.Linq.Expressions.Expression<Func<Booking, BookingDTO>> ToBookingDTO() => x => new BookingDTO
    {
        Id = x.Id,
        GuestId = x.GuestId,
        GuestName = x.Guest.Name,
        RoomId = x.RoomId,
        RoomNumber = x.Room.Number,
        RoomTypeName = x.Room.RoomType.Name,
        CheckIn = x.CheckIn,
        CheckOut = x.CheckOut,
        NumberOfGuests = x.NumberOfGuests,
        Status = x.Status,
        TotalPrice = x.TotalPrice,
        CreatedAt = x.CreatedAt
    };
}
