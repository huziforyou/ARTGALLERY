using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtGallery.Models
{
    public class Artwork
    {
        public int Id { get; set; }
        
        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        
        public string? ImageUrl { get; set; }
        
        public bool IsAuction { get; set; }
        
        public DateTime? AuctionEndDate { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? Technique { get; set; }

        [StringLength(100)]
        public string? Dimensions { get; set; }
        
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        
        public int ArtistId { get; set; }
        public Artist? Artist { get; set; }
        
        public ICollection<Bid> Bids { get; set; } = new List<Bid>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
