using System.ComponentModel.DataAnnotations;

namespace PanzioProject.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Required]
        public int Number { get; set; }

        public int Floor { get; set; }

        public int RoomTypeId { get; set; }

        public RoomType RoomType { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
