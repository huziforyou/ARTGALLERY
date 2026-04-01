using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtGallery.Models
{
    public class Bid
    {
        public int Id { get; set; }
        
        public int ArtworkId { get; set; }
        public Artwork Artwork { get; set; } = null!;
        
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        
        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal BidAmount { get; set; }
        
        public DateTime BidTime { get; set; } = DateTime.Now;
        
        public string Status { get; set; } = "Active"; // Active, Won, Lost
    }
}
