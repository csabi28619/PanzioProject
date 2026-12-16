namespace PanzioProject.DTOs.Reports;

public class RevenueReportDTO
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class OccupancyReportDTO
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public double OccupancyRate { get; set; }
    public int OccupiedRoomNights { get; set; }
    public int AvailableRoomNights { get; set; }
}

public class AverageRatingReportDTO
{
    public double? AverageRating { get; set; }
    public int ReviewCount { get; set; }
}

public class ActiveGuestReportDTO
{
    public int GuestId { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public int BookingCount { get; set; }
}
