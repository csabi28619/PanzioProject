using System.ComponentModel.DataAnnotations;

namespace PanzioProject.DTOs.Guests
{
    public class UpdateGuestDTO
    {
        [Required(ErrorMessage = "A vendég neve kötelező.")]
        [MaxLength(100, ErrorMessage = "A név maximum 100 karakter lehet.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Az e-mail-cím kötelező.")]
        [EmailAddress(ErrorMessage = "Érvényes e-mail-címet adj meg.")]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }
    }
}
