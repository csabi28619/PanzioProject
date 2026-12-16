using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProject.Data;
using PanzioProject.DTOs.Reviews;
using PanzioProject.Models;

namespace PanzioProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReviewController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReviewDTO>>> GetReviews([FromQuery] int? guestId)
    {
        var query = _context.Reviews.AsNoTracking().AsQueryable();
        if (guestId.HasValue)
            query = query.Where(x => x.Booking.GuestId == guestId.Value);
        var reviews = await query.OrderByDescending(x => x.CreatedAt)
            .Select(ToReviewDTO()).ToListAsync();
        return Ok(reviews);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReviewDTO>> GetReview(int id)
    {
        var review = await _context.Reviews.AsNoTracking().Where(x => x.Id == id)
            .Select(ToReviewDTO()).FirstOrDefaultAsync();
        return review == null ? NotFound() : Ok(review);
    }

    [HttpGet("by-booking/{bookingId:int}")]
    public async Task<ActionResult<ReviewDTO>> GetReviewByBooking(int bookingId)
    {
        var review = await _context.Reviews.AsNoTracking().Where(x => x.BookingId == bookingId)
            .Select(ToReviewDTO()).FirstOrDefaultAsync();
        return review == null ? NotFound() : Ok(review);
    }

    [HttpPost]
    public async Task<ActionResult<ReviewDTO>> CreateReview(CreateReviewDTO dto)
    {
        var booking = await _context.Bookings.FirstOrDefaultAsync(x => x.Id == dto.BookingId);
        if (booking == null)
            return NotFound("The specified booking does not exist.");
        if (booking.Status != BookingStatuses.CheckedOut)
            return Conflict("A review can only be submitted after the stay has been completed.");
        if (await _context.Reviews.AnyAsync(x => x.BookingId == dto.BookingId))
            return Conflict("This booking already has a review.");

        var review = new Review
        {
            BookingId = dto.BookingId,
            Rating = dto.Rating,
            Comment = dto.Comment?.Trim(),
            CreatedAt = DateTime.UtcNow
        };
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        var result = await _context.Reviews.AsNoTracking().Where(x => x.Id == review.Id)
            .Select(ToReviewDTO()).FirstAsync();
        return CreatedAtAction(nameof(GetReview), new { id = review.Id }, result);
    }

    private static System.Linq.Expressions.Expression<Func<Review, ReviewDTO>> ToReviewDTO() => x => new ReviewDTO
    {
        Id = x.Id,
        BookingId = x.BookingId,
        GuestId = x.Booking.GuestId,
        GuestName = x.Booking.Guest.Name,
        Rating = x.Rating,
        Comment = x.Comment,
        CreatedAt = x.CreatedAt
    };
}
