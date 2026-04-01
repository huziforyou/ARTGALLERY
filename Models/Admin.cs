using System.ComponentModel.DataAnnotations;

namespace ArtGallery.Models
{
    public class Admin
    {
        public int Id { get; set; }
        
        [Required, StringLength(100)]
        public string UserName { get; set; } = string.Empty;
        
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required, StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;
        
        public string? FullName { get; set; }
    }
}
