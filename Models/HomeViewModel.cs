using ArtGallery.Models;

namespace ArtGallery.Models
{
    public class HomeViewModel
    {
        public List<Artwork> FeaturedArtworks { get; set; } = new List<Artwork>();
        public List<Artwork> LatestArtworks { get; set; } = new List<Artwork>();
        public List<Artist> ArtistSpotlight { get; set; } = new List<Artist>();
    }
}
