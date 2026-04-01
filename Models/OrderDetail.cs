using System.ComponentModel.DataAnnotations.Schema;

namespace ArtGallery.Models
{
    public class OrderDetail
    {
        public int Id { get; set; }
        
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        
        public int ArtworkId { get; set; }
        public Artwork Artwork { get; set; } = null!;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
        
        public int Quantity { get; set; } = 1;
    }
}
