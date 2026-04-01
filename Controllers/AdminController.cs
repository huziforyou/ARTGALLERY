using ArtGallery.Data;
using ArtGallery.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ArtGallery.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ArtGalleryContext _context;

        public AdminController(ArtGalleryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var stats = new AdminDashboardViewModel
            {
                TotalArtworks = await _context.Artworks.CountAsync(),
                TotalArtists = await _context.Artists.CountAsync(),
                TotalCustomers = await _context.Customers.CountAsync(),
                TotalOrders = await _context.Orders.CountAsync(),
                RecentOrders = await _context.Orders
                    .Include(o => o.Customer)
                    .OrderByDescending(o => o.OrderDate)
                    .Take(5)
                    .ToListAsync()
            };
            // Ensure RecentOrders is never null
            if (stats.RecentOrders == null) stats.RecentOrders = new List<Order>();
            return View(stats);
        }

        // --- Artwork Management ---
        public async Task<IActionResult> Artworks()
        {
            var artworks = await _context.Artworks
                .Include(a => a.Artist)
                .Include(a => a.Category)
                .ToListAsync();
            return View(artworks);
        }

        public async Task<IActionResult> CreateArtwork()
        {
            ViewBag.ArtistId = new SelectList(await _context.Artists.ToListAsync(), "Id", "Name");
            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateArtwork(Artwork artwork, IFormFile? imageFile)
        {
            // Remove navigation properties from validation to avoid "Required" errors
            ModelState.Remove("Artist");
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);
                    
                    // Create directory if not exists
                    Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    artwork.ImageUrl = "/uploads/" + fileName;
                }

                artwork.CreatedDate = DateTime.Now;
                _context.Artworks.Add(artwork);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Artworks));
            }
            ViewBag.ArtistId = new SelectList(await _context.Artists.ToListAsync(), "Id", "Name", artwork.ArtistId);
            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", artwork.CategoryId);
            return View(artwork);
        }

        public async Task<IActionResult> EditArtwork(int id)
        {
            var artwork = await _context.Artworks.FindAsync(id);
            if (artwork == null) return NotFound();

            ViewBag.ArtistId = new SelectList(await _context.Artists.ToListAsync(), "Id", "Name", artwork.ArtistId);
            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", artwork.CategoryId);
            return View(artwork);
        }

        [HttpPost]
        public async Task<IActionResult> EditArtwork(Artwork artwork, IFormFile? imageFile)
        {
            ModelState.Remove("Artist");
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);
                    
                    Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    artwork.ImageUrl = "/uploads/" + fileName;
                }

                _context.Update(artwork);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Artworks));
            }
            ViewBag.ArtistId = new SelectList(await _context.Artists.ToListAsync(), "Id", "Name", artwork.ArtistId);
            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", artwork.CategoryId);
            return View(artwork);
        }

        public async Task<IActionResult> DeleteArtwork(int id)
        {
            var artwork = await _context.Artworks.FindAsync(id);
            if (artwork != null)
            {
                _context.Artworks.Remove(artwork);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Artworks));
        }

        // --- Artist Management ---
        public async Task<IActionResult> Artists()
        {
            var artists = await _context.Artists
                .Include(a => a.Artworks)
                .ToListAsync();
            return View(artists);
        }

        public IActionResult CreateArtist()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateArtist(Artist artist, IFormFile? profilePictureFile)
        {
            if (ModelState.IsValid)
            {
                if (profilePictureFile != null && profilePictureFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(profilePictureFile.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);
                    
                    Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await profilePictureFile.CopyToAsync(stream);
                    }
                    artist.ProfilePicture = "/uploads/" + fileName;
                }

                _context.Artists.Add(artist);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Artists));
            }
            return View(artist);
        }

        public async Task<IActionResult> EditArtist(int id)
        {
            var artist = await _context.Artists.FindAsync(id);
            if (artist == null) return NotFound();
            return View(artist);
        }

        [HttpPost]
        public async Task<IActionResult> EditArtist(Artist artist, IFormFile? profilePictureFile)
        {
            if (ModelState.IsValid)
            {
                if (profilePictureFile != null && profilePictureFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(profilePictureFile.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);
                    
                    Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await profilePictureFile.CopyToAsync(stream);
                    }
                    artist.ProfilePicture = "/uploads/" + fileName;
                }

                _context.Update(artist);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Artists));
            }
            return View(artist);
        }

        public async Task<IActionResult> DeleteArtist(int id)
        {
            var artist = await _context.Artists.FindAsync(id);
            if (artist != null)
            {
                // Check if artist has artworks
                var hasArtworks = await _context.Artworks.AnyAsync(a => a.ArtistId == id);
                if (hasArtworks)
                {
                    TempData["Error"] = "Cannot delete artist with existing artworks.";
                    return RedirectToAction(nameof(Artists));
                }

                _context.Artists.Remove(artist);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Artists));
        }

        // --- Customer Management ---
        public async Task<IActionResult> Customers()
        {
            var customers = await _context.Customers
                .Include(c => c.Orders)
                .ToListAsync();
            return View(customers);
        }

        // --- Orders Management ---
        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Artwork)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return View(orders);
        }

        public async Task<IActionResult> OrderDetails(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Payment)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Artwork)
                .FirstOrDefaultAsync(o => o.Id == id);
            
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Orders));
        }

        // --- Payments Management ---
        public async Task<IActionResult> Payments()
        {
            var payments = await _context.Payments
                .Include(p => p.Order)
                .ThenInclude(o => o.Customer)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
            return View(payments);
        }
    }

    public class AdminDashboardViewModel
    {
        public int TotalArtworks { get; set; }
        public int TotalArtists { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }
        public List<Order> RecentOrders { get; set; } = new List<Order>();
    }
}
