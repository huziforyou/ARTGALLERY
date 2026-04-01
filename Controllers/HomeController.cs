using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ArtGallery.Models;
using ArtGallery.Data;
using Microsoft.EntityFrameworkCore;

namespace ArtGallery.Controllers;

public class HomeController : Controller
{
    private readonly ArtGalleryContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ArtGalleryContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            FeaturedArtworks = await _context.Artworks
                .Include(a => a.Artist)
                .OrderBy(a => Guid.NewGuid()) // Random for now
                .Take(4)
                .ToListAsync(),
            LatestArtworks = await _context.Artworks
                .Include(a => a.Artist)
                .OrderByDescending(a => a.CreatedDate)
                .Take(8)
                .ToListAsync(),
            ArtistSpotlight = await _context.Artists
                .OrderBy(a => a.Name)
                .Take(3)
                .ToListAsync()
        };
        return View(model);
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
