namespace PanzioProject.DTOs.Rooms
{
    public class RoomDTO
    {
        public int Id { get; set; }

        public int Number { get; set; }

        public int Floor { get; set; }

        public int RoomTypeId { get; set; }

        public string RoomTypeName { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
