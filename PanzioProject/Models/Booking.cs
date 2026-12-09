using System.ComponentModel.DataAnnotations;

namespace PanzioProject.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int GuestId { get; set; }

        public Guest Guest { get; set; } = null!;

        public int RoomId { get; set; }

        public Room Room { get; set; } = null!;

        public DateTime CheckIn { get; set; }

        public DateTime CheckOut { get; set; }

        [Range(1, 10)]
        public int NumberOfGuests { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Függő";

        [Range(typeof(decimal), "0", "999999999")]
        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Review? Review { get; set; }
    }
}
