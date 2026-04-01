using System.ComponentModel.DataAnnotations;

namespace ArtGallery.Models
{
    public class Category
    {
        public int Id { get; set; }
        
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public ICollection<Artwork> Artworks { get; set; } = new List<Artwork>();
    }
}
