using EcommWeb.Data;
using EcommWeb.Models;
using EcommWeb.Repository.Interface;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "User")]
public class UserPanelController : Controller
{
    private readonly EcommerceDbContext _context;
    private readonly IProductRepository _productRepository;

    // Inject DbContext and ProductRepository through constructor
    public UserPanelController(EcommerceDbContext context, IProductRepository productRepository)
    {
        _context = context;
        _productRepository = productRepository;
    }

    // Display all available products to the user
    public async Task<IActionResult> Index()
    {
        var products = await _productRepository.GetAllProductsWithDetailsAsync();
        return View(products.ToList());  // Convert to List for easier use in the view
    }

    // Add a product to the cart (stored in cookies)
    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId)
    {
        var product = await _productRepository.GetProductByIdAsync(productId);

        if (product == null)
            return NotFound();

        // Check if stock is available before adding
        if (product.Stock == null || product.Stock <= 0)
        {
            TempData["Error"] = $"Sorry, {product.Name} is out of stock.";
            return RedirectToAction("Index");
        }


        var cart = GetCart();
        var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);

        if (existingItem != null)
        {
            // Increase quantity in cart only if stock is enough
            if (product.Stock < 1)
            {
                TempData["Error"] = $"Not enough stock for {product.Name}.";
                return RedirectToAction("Index");
            }
            existingItem.Quantity++;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                Quantity = 1
            });
        }

        // Decrease stock in database by 1
        product.Stock -= 1;
        await _productRepository.UpdateProductAsync(product);

        SaveCart(cart);

        TempData["Message"] = $"{product.Name} added to cart.";
        return RedirectToAction("Index");
    }


    // View current cart items
    public IActionResult ViewCart()
    {
        var cart = GetCart();
        return View(cart);
    }

    // Helper method to get cart from cookies
    private List<CartItem> GetCart()
    {
        string userId = User.Identity.IsAuthenticated
            ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value
            : "guest";

        string cookieName = $"Cart_{userId}";

        var cookie = Request.Cookies[cookieName];
        if (!string.IsNullOrEmpty(cookie))
        {
            return JsonConvert.DeserializeObject<List<CartItem>>(cookie) ?? new List<CartItem>();
        }
        return new List<CartItem>();
    }


    // Helper method to save cart to cookies
    private void SaveCart(List<CartItem> cart)
    {
        string userId = User.Identity.IsAuthenticated
            ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value
            : "guest";

        string cookieName = $"Cart_{userId}";

        var cartJson = JsonConvert.SerializeObject(cart);

        CookieOptions options = new CookieOptions
        {
            Expires = DateTime.Now.AddDays(7),
            HttpOnly = true,
            Secure = true, // Set to true if your site uses HTTPS
            IsEssential = true
        };

        Response.Cookies.Append(cookieName, cartJson, options);
    }


    // Remove an item from the cart
    [HttpPost]
    public async Task<IActionResult> RemoveFromCart(int productId)
    {
        var cart = GetCart();
        var itemToRemove = cart.FirstOrDefault(c => c.ProductId == productId);

        if (itemToRemove != null)
        {
            // Update stock in the database: increase by removed quantity
            var product = await _productRepository.GetProductByIdAsync(productId);
            if (product != null)
            {
                product.Stock += itemToRemove.Quantity;
                await _productRepository.UpdateProductAsync(product);
            }



            cart.Remove(itemToRemove);
            SaveCart(cart);
            TempData["Message"] = $"{itemToRemove.Name} removed from cart.";
        }

        return RedirectToAction("ViewCart");
    }


    // Display the checkout form
    [HttpGet]
    public IActionResult Checkout()
    {
        var cart = GetCart();
        if (cart.Count == 0) return RedirectToAction("ViewCart");

        var model = new CheckoutViewModel
        {
            CartItems = cart
        };
        return View(model);
    }

    // Handle the checkout form submission and create an order
    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = GetCart();
        if (!cart.Any()) return RedirectToAction("ViewCart");

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var order = new Order
        {
            UserId = userId!,
            ShippingAddress = model.ShippingAddress,
            BillingAddress = model.BillingAddress,
            TotalAmount = cart.Sum(c => c.Price * c.Quantity),
            OrderItems = cart.Select(c => new OrderItem
            {
                ProductId = c.ProductId,
                ProductName = c.Name,
                Quantity = c.Quantity,
                Price = c.Price
            }).ToList()
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        HttpContext.Session.Remove("Cart"); // Optional cleanup, even though you're using cookies
        TempData["Message"] = "Order placed successfully!";
        return RedirectToAction("OrderSummary", new { id = order.Id });
    }

    // Show summary of a specific order
    public async Task<IActionResult> OrderSummary(int id)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return NotFound();

        return View(order);
    }
}
