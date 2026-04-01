using ArtGallery.Data;
using ArtGallery.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtGallery.Controllers
{
    public class ArtworksController : Controller
    {
        private readonly ArtGalleryContext _context;

        public ArtworksController(ArtGalleryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? categoryId, string? searchTerm, string? sortOrder, decimal? minPrice, decimal? maxPrice)
        {
            IQueryable<Artwork> artworks = _context.Artworks.Include(a => a.Artist).Include(a => a.Category);

            // Filtering
            if (categoryId.HasValue)
            {
                artworks = artworks.Where(a => a.CategoryId == categoryId);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                artworks = artworks.Where(a => a.Title.Contains(searchTerm) || (a.Artist != null && a.Artist.Name.Contains(searchTerm)));
            }

            if (minPrice.HasValue)
            {
                artworks = artworks.Where(a => a.Price >= minPrice);
            }

            if (maxPrice.HasValue)
            {
                artworks = artworks.Where(a => a.Price <= maxPrice);
            }

            // Sorting
            switch (sortOrder)
            {
                case "price_asc":
                    artworks = artworks.OrderBy(a => a.Price);
                    break;
                case "price_desc":
                    artworks = artworks.OrderByDescending(a => a.Price);
                    break;
                case "newest":
                    artworks = artworks.OrderByDescending(a => a.CreatedDate);
                    break;
                default:
                    artworks = artworks.OrderBy(a => a.Title);
                    break;
            }

            var viewModel = new GalleryViewModel
            {
                Artworks = await artworks.ToListAsync(),
                Categories = await _context.Categories.ToListAsync(),
                SelectedCategoryId = categoryId,
                SearchTerm = searchTerm,
                SortOrder = sortOrder,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var artwork = await _context.Artworks
                .Include(a => a.Artist)
                .Include(a => a.Category)
                .Include(a => a.Bids)
                .ThenInclude(b => b.Customer)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (artwork == null)
            {
                return NotFound();
            }

            // Check if it's in user's favorites
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                ViewBag.IsFavorite = await _context.Favorites.AnyAsync(f => f.ArtworkId == id && f.CustomerId == userId);
            }

            return View(artwork);
        }

        public async Task<IActionResult> New()
        {
            var artworks = await _context.Artworks
                .Include(a => a.Artist)
                .OrderByDescending(a => a.CreatedDate)
                .Take(12)
                .ToListAsync();

            return View(artworks);
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> ToggleFavorite(int artworkId)
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var existingFavorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.ArtworkId == artworkId && f.CustomerId == userId);

            if (existingFavorite != null)
            {
                _context.Favorites.Remove(existingFavorite);
            }
            else
            {
                _context.Favorites.Add(new Favorite { ArtworkId = artworkId, CustomerId = userId });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = artworkId });
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> PlaceBid(int artworkId, decimal bidAmount)
        {
            var artwork = await _context.Artworks.Include(a => a.Bids).FirstOrDefaultAsync(a => a.Id == artworkId);
            if (artwork == null || !artwork.IsAuction) return NotFound();

            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            
            // Basic bid validation
            var maxBid = artwork.Bids?.Max(b => b.BidAmount) ?? artwork.Price;
            if (bidAmount <= maxBid)
            {
                ModelState.AddModelError("", "Bid must be higher than the current maximum bid.");
                return RedirectToAction(nameof(Details), new { id = artworkId });
            }

            var bid = new Bid
            {
                ArtworkId = artworkId,
                CustomerId = userId,
                BidAmount = bidAmount,
                BidTime = DateTime.Now,
                Status = "Active"
            };

            _context.Bids.Add(bid);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = artworkId });
        }
    }
}

