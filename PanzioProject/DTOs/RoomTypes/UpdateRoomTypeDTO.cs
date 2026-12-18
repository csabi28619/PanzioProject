using System.ComponentModel.DataAnnotations;

namespace PanzioProject.DTOs.RoomTypes
{
    public class UpdateRoomTypeDTO
    {
        [Required(ErrorMessage = "A szobatípus neve kötelező.")]
        [MaxLength(50, ErrorMessage = "A név maximum 50 karakter lehet.")]
        public string Name { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "A férőhely 1 és 10 között lehet.")]
        public int Capacity { get; set; }

        [Range(typeof(decimal), "0.01", "999999999",
            ErrorMessage = "Az árnak pozitívnak kell lennie.", ParseLimitsInInvariantCulture = true)]
        public decimal PricePerNight { get; set; }

        public string? Description { get; set; }
    }
}
