namespace PanzioProject.DTOs.Bookings;

public class BookingDTO
{
    public int Id { get; set; }
    public int GuestId { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public int RoomId { get; set; }
    public int RoomNumber { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public int NumberOfGuests { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateBookingDTO
{
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
    public int GuestId { get; set; }

    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }

    [System.ComponentModel.DataAnnotations.Range(1, 10)]
    public int NumberOfGuests { get; set; }
}

public class UpdateBookingDTO : CreateBookingDTO
{
}

public class UpdateBookingStatusDTO
{
    [System.ComponentModel.DataAnnotations.Required]
    public string Status { get; set; } = string.Empty;
}

public class BookingPageDTO
{
    public IEnumerable<BookingDTO> Items { get; set; } = [];
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}

public class AvailableRoomDTO
{
    public int Id { get; set; }
    public int Number { get; set; }
    public int Floor { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
}
