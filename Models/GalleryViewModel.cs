using ArtGallery.Models;

namespace ArtGallery.Models
{
    public class GalleryViewModel
    {
        public List<Artwork> Artworks { get; set; } = new List<Artwork>();
        public List<Category> Categories { get; set; } = new List<Category>();
        public int? SelectedCategoryId { get; set; }
        public string? SearchTerm { get; set; }
        public string? SortOrder { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}
