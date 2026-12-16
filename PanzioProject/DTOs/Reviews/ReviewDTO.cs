namespace PanzioProject.DTOs.Reviews;

public class ReviewDTO
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int GuestId { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateReviewDTO
{
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
    public int BookingId { get; set; }

    [System.ComponentModel.DataAnnotations.Range(1, 5)]
    public int Rating { get; set; }

    [System.ComponentModel.DataAnnotations.MaxLength(2000)]
    public string? Comment { get; set; }
}
