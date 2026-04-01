using ArtGallery.Data;
using ArtGallery.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtGallery.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CheckoutController : Controller
    {
        private readonly ArtGalleryContext _context;

        public CheckoutController(ArtGalleryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int artworkId)
        {
            var artwork = await _context.Artworks
                .Include(a => a.Artist)
                .FirstOrDefaultAsync(a => a.Id == artworkId);

            if (artwork == null) return NotFound();

            return View(artwork);
        }

        [HttpPost]
        public async Task<IActionResult> ProcessPayment(int artworkId, string paymentMethod)
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var artwork = await _context.Artworks.FindAsync(artworkId);

            if (artwork == null) return NotFound();

            // Create Order
            var order = new Order
            {
                CustomerId = userId,
                OrderDate = DateTime.Now,
                TotalAmount = artwork.Price,
                Status = "Paid",
                ShippingAddress = "Simulated Address"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Create OrderDetail
            var orderDetail = new OrderDetail
            {
                OrderId = order.Id,
                ArtworkId = artwork.Id,
                UnitPrice = artwork.Price,
                Quantity = 1
            };

            _context.OrderDetails.Add(orderDetail);

            // Create Payment
            var payment = new Payment
            {
                OrderId = order.Id,
                Amount = artwork.Price,
                PaymentDate = DateTime.Now,
                Status = "Completed",
                PaymentMethod = paymentMethod,
                TransactionId = "TXN-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper()
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Confirmation", new { orderId = order.Id });
        }

        public async Task<IActionResult> Confirmation(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Artwork)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) return NotFound();

            return View(order);
        }

        public async Task<IActionResult> OrderHistory()
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Artwork)
                .Where(o => o.CustomerId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }
    }
}
