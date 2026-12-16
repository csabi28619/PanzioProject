using System.ComponentModel.DataAnnotations;

namespace PanzioProject.DTOs.Rooms
{
    public class CreateRoomDTO
    {
        [Range(1, int.MaxValue,
       ErrorMessage = "A szobaszámnak pozitívnak kell lennie.")]
        public int Number { get; set; }

        public int Floor { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Érvényes szobatípust kell megadni.")]
        public int RoomTypeId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
