using System.ComponentModel.DataAnnotations;

namespace ArtGallery.Models
{
    public class Customer
    {
        public int Id { get; set; }
        
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;
        
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required, StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;
        
        public string? Address { get; set; }
        
        public string? Phone { get; set; }
        
        public string? ProfilePicture { get; set; }
        
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Bid> Bids { get; set; } = new List<Bid>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
