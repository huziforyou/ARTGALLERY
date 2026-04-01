using System.ComponentModel.DataAnnotations;

namespace ArtGallery.Models
{
    public class Favorite
    {
        public int Id { get; set; }
        
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        
        public int ArtworkId { get; set; }
        public Artwork Artwork { get; set; } = null!;
        
        public DateTime AddedDate { get; set; } = DateTime.Now;
    }
}
