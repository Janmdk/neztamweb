using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeztamWeb.Data;
using NeztamWeb.Models.ViewModels;

namespace NeztamWeb.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(ApplicationDbContext context, ILogger<DashboardController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Display dashboard with data from database views
        public async Task<IActionResult> Index()
        {
            try
            {
                var viewData = new Dictionary<string, object>();

                // Get product sales data
                var productSales = await _context.Products
                    .Select(p => new ProductSalesViewModel
                    {
                        ProductId = p.Id,
                        ProductName = p.Name,
                        Price = p.Price,
                        TotalSold = p.OrderDetails!.Sum(od => od.Quantity),
                        TotalRevenue = p.OrderDetails!.Sum(od => od.TotalPrice)
                    })
                    .ToListAsync();

                viewData["ProductSales"] = productSales;

                // Get order summary
                var orderSummary = await _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderDetails)
                    .Select(o => new OrderSummaryViewModel
                    {
                        OrderId = o.Id,
                        OrderDate = o.OrderDate,
                        TotalAmount = o.TotalAmount,
                        Status = o.Status,
                        CustomerName = o.User!.FirstName + " " + o.User.LastName,
                        ItemCount = o.OrderDetails!.Count
                    })
                    .ToListAsync();

                viewData["OrderSummary"] = orderSummary;

                return View(viewData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard");
                ModelState.AddModelError("", "Error loading dashboard data");
                return View();
            }
        }

        // API endpoint for products
        [HttpGet("api/products")]
        [Authorize]
        public async Task<IActionResult> GetProducts()
        {
            try
            {
                var products = await _context.Products.ToListAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching products");
                return BadRequest("Error fetching products");
            }
        }

        // API endpoint for orders
        [HttpGet("api/orders")]
        [Authorize]
        public async Task<IActionResult> GetOrders()
        {
            try
            {
                var orders = await _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderDetails)
                    .ToListAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching orders");
                return BadRequest("Error fetching orders");
            }
        }

        // API endpoint for sales summary
        [HttpGet("api/sales-summary")]
        [Authorize]
        public async Task<IActionResult> GetSalesSummary()
        {
            try
            {
                var summary = new
                {
                    TotalOrders = await _context.Orders.CountAsync(),
                    TotalRevenue = await _context.Orders.SumAsync(o => o.TotalAmount),
                    TotalProducts = await _context.Products.CountAsync(),
                    TotalSales = await _context.OrderDetails.SumAsync(od => od.Quantity)
                };
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sales summary");
                return BadRequest("Error fetching sales summary");
            }
        }
    }
}
