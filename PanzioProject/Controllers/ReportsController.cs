using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProject.Data;
using PanzioProject.DTOs.Reports;
using PanzioProject.Models;

namespace PanzioProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("total-revenue")]
    public async Task<ActionResult<RevenueReportDTO>> GetRevenue(
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            return BadRequest("The from date must not be after the to date.");

        var query = _context.Bookings.AsNoTracking()
            .Where(x => x.Status != BookingStatuses.Cancelled);
        if (from.HasValue)
            query = query.Where(x => x.CheckIn >= from.Value.Date);
        if (to.HasValue)
            query = query.Where(x => x.CheckIn < to.Value.Date.AddDays(1));

        return Ok(new RevenueReportDTO
        {
            From = from?.Date,
            To = to?.Date,
            TotalRevenue = await query.SumAsync(x => (decimal?)x.TotalPrice) ?? 0m
        });
    }

    [HttpGet("occupancy")]
    public async Task<ActionResult<OccupancyReportDTO>> GetOccupancy(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to)
    {
        from = from.Date;
        to = to.Date;
        if (to <= from)
            return BadRequest("The to date must be after the from date.");

        var activeRoomCount = await _context.Rooms.CountAsync(x => x.IsActive);
        var bookings = await _context.Bookings.AsNoTracking()
            .Where(x => x.Room.IsActive && x.Status != BookingStatuses.Cancelled && x.CheckIn < to && x.CheckOut > from)
            .Select(x => new { x.CheckIn, x.CheckOut })
            .ToListAsync();
        var occupiedNights = bookings.Sum(x =>
        {
            var start = x.CheckIn.Date > from ? x.CheckIn.Date : from;
            var end = x.CheckOut.Date < to ? x.CheckOut.Date : to;
            return (end - start).Days;
        });
        var availableNights = activeRoomCount * (to - from).Days;

        return Ok(new OccupancyReportDTO
        {
            From = from,
            To = to,
            OccupiedRoomNights = occupiedNights,
            AvailableRoomNights = availableNights,
            OccupancyRate = availableNights == 0 ? 0 : occupiedNights * 100d / availableNights
        });
    }

    [HttpGet("average-rating")]
    public async Task<ActionResult<AverageRatingReportDTO>> GetAverageRating()
    {
        var aggregate = await _context.Reviews.AsNoTracking()
            .GroupBy(_ => 1)
            .Select(group => new
            {
                Average = (double?)group.Average(x => x.Rating),
                Count = group.Count()
            })
            .FirstOrDefaultAsync();

        return Ok(new AverageRatingReportDTO
        {
            AverageRating = aggregate?.Average,
            ReviewCount = aggregate?.Count ?? 0
        });
    }

    [HttpGet("most-active-guests")]
    public async Task<ActionResult<IEnumerable<ActiveGuestReportDTO>>> GetMostActiveGuests(
        [FromQuery] int limit = 10)
    {
        if (limit is < 1 or > 100)
            return BadRequest("Limit must be between 1 and 100.");

        var guests = await _context.Bookings.AsNoTracking()
            .Where(x => x.Status != BookingStatuses.Cancelled)
            .GroupBy(x => new { x.GuestId, x.Guest.Name })
            .Select(group => new ActiveGuestReportDTO
            {
                GuestId = group.Key.GuestId,
                GuestName = group.Key.Name,
                BookingCount = group.Count()
            })
            .OrderByDescending(x => x.BookingCount)
            .ThenBy(x => x.GuestName)
            .Take(limit)
            .ToListAsync();

        return Ok(guests);
    }
}
