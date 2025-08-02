using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TequliasRestaurant.Data;
using TequliasRestaurant.Models;
using static NuGet.Packaging.PackagingConstants;
using Stripe.Checkout;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Text.Json;


namespace TequliasRestaurant.Controllers
{
    [Authorize(Roles = "Customer,Owner")]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Create(string searchString)
        {
            // Get existing model or create new (but without Products yet)
            var model = HttpContext.Session.Get<OrderViewModel>("OrderViewModel") ?? new OrderViewModel
            {
                OrderItems = new List<OrderItemViewModel>()
            };

            // Always apply search (even if model came from session)
            model.Products = string.IsNullOrEmpty(searchString)
                ? await _context.Products.ToListAsync()
                : await _context.Products.Where(p => p.Name.Contains(searchString)).ToListAsync();

            // Save to session (optional - only if you want future calls to keep these products)
            HttpContext.Session.Set("OrderViewModel", model);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddItem(int prodId, int prodQty)
        {
            var product = await _context.Products.FindAsync(prodId);
            if (product == null)
            {
                return NotFound();
            }
            
            
            // Retrieve or create an OrderViewModel from session or other state management
            var model = HttpContext.Session.Get<OrderViewModel>("OrderViewModel") ?? new OrderViewModel
            {
                OrderItems = new List<OrderItemViewModel>(),
                Products = await _context.Products.ToListAsync()
            };

            // Check if the product is already in the order
            var existingItem = model.OrderItems.FirstOrDefault(oi => oi.ProductId == prodId);

            // If the product is already in the order, update the quantity
            if (prodQty <= 0)
            {
                return RedirectToAction("Create", model);
            }
            if (prodQty > product.Stock)
            {
                TempData["ErrorMessage"] = $"Only {product.Stock} items available in stock!";
                return RedirectToAction("Create");
            }
            if (existingItem != null)
            {
                existingItem.Quantity += prodQty;
            }
            else
            {
                model.OrderItems.Add(new OrderItemViewModel
                {
                    ProductId = product.ProductId,
                    Price = product.Price,
                    Quantity = prodQty,
                    ProductName = product.Name
                });
            }

            // Update the total amount
            model.TotalAmount = model.OrderItems.Sum(oi => oi.Price * oi.Quantity);

            // Save updated OrderViewModel to session
            HttpContext.Session.Set("OrderViewModel", model);

            


            // Redirect back to Create to show updated order items
            return RedirectToAction("Create", model);
        }

        [HttpGet]
        public async Task<IActionResult> Cart()
        {
            var model = HttpContext.Session.Get<OrderViewModel>("OrderViewModel");
            if (model == null || model.OrderItems.Count == 0)
            {
                return RedirectToAction("Create");
            }
            return View(model);
        }


        [HttpPost]
        public IActionResult ClearCart()
        {
            // Remove the cart from session
            HttpContext.Session.Remove("OrderViewModel");

            // Optional: Add a confirmation message
            TempData["SuccessMessage"] = "Your cart has been cleared.";

            return RedirectToAction("Create"); // Redirect back to the order page
        }




        [HttpGet]
        public async Task<IActionResult> ViewOrders()
        {
         
            var userId = _userManager.GetUserId(User);

            var userOrders = await _context.Orders
                                 .Include(p => p.OrderItems)
                                 .ThenInclude(pr => pr.Product)
                                 .Where(o => o.UserId == userId)
                                 .ToListAsync();

            return View(userOrders);
        }


        

        [HttpPost]
        public async Task<IActionResult> CreateCheckout(decimal TotalAmount)
        {
            // Get cart from session
            var model = HttpContext.Session.Get<OrderViewModel>("OrderViewModel");
            if (model == null || model.OrderItems.Count == 0)
            {
                return RedirectToAction("Create");
            }

            // Store cart in TempData (for retrieval after Stripe redirect)
            TempData["PendingOrder"] = JsonSerializer.Serialize(model);
            TempData.Keep("PendingOrder"); // Persist for next request

            // Create Stripe session (but don't save order yet)
            var domain = "https://localhost:7014";
            var options = new SessionCreateOptions
            {
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    UnitAmount = (long)(TotalAmount * 100),
                    Currency = "usd",
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = "Tequlias Restaurant Order"
                    }
                },
                Quantity = 1,
            },
        },
                Mode = "payment",
                SuccessUrl = domain + $"/Order/Success?session_id={{CHECKOUT_SESSION_ID}}",
                CancelUrl = domain + "/Order/Cancel",
            };

            var service = new SessionService();
            Session session = service.Create(options);

            return Redirect(session.Url);
        }

        


        [HttpGet]
        public async Task<IActionResult> Success(string session_id)
        {
            // Retrieve pending order from TempData
            if (!TempData.ContainsKey("PendingOrder"))
            {
                return RedirectToAction("Create");
            }

            var model = JsonSerializer.Deserialize<OrderViewModel>(
                TempData["PendingOrder"].ToString()
            );

            // Verify Stripe payment (optional but recommended)
            var service = new SessionService();
            var session = await service.GetAsync(session_id);

            if (session.PaymentStatus != "paid")
            {
                return RedirectToAction("Cancel");
            }

            // Save order & update stock (inside a transaction)
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = new Order
                {
                    OrderDate = DateTime.Now,
                    TotalAmount = model.TotalAmount,
                    UserId = _userManager.GetUserId(User),
                    OrderItems = model.OrderItems.Select(oi => new OrderItem
                    {
                        ProductId = oi.ProductId,
                        Quantity = oi.Quantity,
                        Price = oi.Price
                    }).ToList()
                };

                // Update stock
                var productIds = order.OrderItems.Select(oi => oi.ProductId).ToList();
                var products = await _context.Products
                    .Where(p => productIds.Contains(p.ProductId))
                    .ToListAsync();

                foreach (var orderItem in order.OrderItems)
                {
                    var product = products.First(p => p.ProductId == orderItem.ProductId);
                    product.Stock -= orderItem.Quantity;
                }

                await _context.Orders.AddAsync(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Clear session cart
                HttpContext.Session.Remove("OrderViewModel");
                TempData.Remove("PendingOrder");

                return View(); // Show success page
            }
            catch
            {
                await transaction.RollbackAsync();
                throw; // Or redirect to error page
            }
        }






        [HttpGet]
        public IActionResult Cancel()
        {
            // Optional: Keep cart in session for editing
            TempData["ErrorMessage"] = "Payment was canceled. You can modify your order.";
            return RedirectToAction("Create");
        }


    }
}
