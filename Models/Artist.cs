using System.ComponentModel.DataAnnotations;

namespace ArtGallery.Models
{
    public class Artist
    {
        public int Id { get; set; }
        
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        public string? Bio { get; set; }
        
        public string? ProfilePicture { get; set; }
        
        public string? Nationality { get; set; }
        
        public ICollection<Artwork> Artworks { get; set; } = new List<Artwork>();
    }
}
