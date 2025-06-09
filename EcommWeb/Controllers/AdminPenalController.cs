using EcommWeb.Data;
using EcommWeb.Models;
using EcommWeb.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace EcommWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminPanelController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IBrandRepository _brandRepository;
        private readonly IProductRepository _productRepository;
        private readonly EcommerceDbContext _context;

        public AdminPanelController(
            ICategoryRepository categoryRepository,
            IBrandRepository brandRepository,
            IProductRepository productRepository,
            EcommerceDbContext context)
        {
            _categoryRepository = categoryRepository;
            _brandRepository = brandRepository;
            _productRepository = productRepository;
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetBrandsByCategory(int categoryId)
        {
            var brands = await _brandRepository.GetByCategoryIdAsync(categoryId);

            // Return JSON data
            return Json(brands);
        }
        //public async Task<IActionResult> Index()
        //{
        //    var products = await _productRepository.GetAllProductsWithDetailsAsync();
        //    return View(products);
        //}

        [HttpPost]
        public async Task<IActionResult> SoftDelete(int id)
        {
            await _productRepository.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> AddAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();

            var model = new ProductViewModel
            {
                Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.Category_Name
                }),
                Brands = [],
                Product = new Product()
            };

            return View(model);
        }


        public async Task<IActionResult> Index(string categoryId, string brandId, decimal? minPrice, decimal? maxPrice, int page = 1)
        {
            // Get all products with details (categories, brands, etc.)
            var products = await _productRepository.GetAllProductsWithDetailsAsync();

            // Filter by category if provided
            if (!string.IsNullOrEmpty(categoryId))
                products = products.Where(p => p.CategoryId.ToString() == categoryId);

            // Filter by brand if provided
            if (!string.IsNullOrEmpty(brandId))
                products = products.Where(p => p.BrandId.ToString() == brandId);

            // Filter by min price
            if (minPrice.HasValue)
                products = products.Where(p => p.Price >= minPrice.Value);

            // Filter by max price
            if (maxPrice.HasValue)
                products = products.Where(p => p.Price <= maxPrice.Value);

            // Convert filtered results to list for paging
            var filteredProducts = products.ToList();

            int totalCount = filteredProducts.Count();
            int pageSize = 6;
            int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            // Validate page bounds
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            // Get current page products
            var pagedProducts = filteredProducts
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Load categories for dropdown
            var categories = await _categoryRepository.GetAllAsync();

            // Load brands either filtered by category or all brands
            IEnumerable<Brand> brands;
            if (int.TryParse(categoryId, out int catId))
            {
                brands = await _brandRepository.GetByCategoryIdAsync(catId);
            }
            else
            {
                brands = await _brandRepository.GetAllAsync();
            }

            // Pass SelectLists to ViewBag for dropdowns, with selected values
            ViewBag.Categories = new SelectList(categories, "CategoryId", "Category_Name", categoryId);

            int? selectedBrandId = null;
            if (int.TryParse(brandId, out int bId))
                selectedBrandId = bId;

            ViewBag.Brands = new SelectList(brands, "BrandId", "Brand_Name", selectedBrandId);

            // Pass filter and pagination info for UI use
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = page;

            return View(pagedProducts);
        }



        // In AdminController.cs

        public async Task<IActionResult> AllOrders()
              {
        var orders = await _context.Orders
            .Include(o => o.User)         // pulls IdentityUser info like Email, UserName
            .Include(o => o.OrderItems)   // pulls related order items
            .ToListAsync();


            return View(orders);
        }




        /////////////
       
        private async Task LoadDropdowns(ProductViewModel model)
        {
            var categories = await _categoryRepository.GetAllAsync();
            model.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.Category_Name
            });

            if (model.Product.CategoryId != 0)
            {
                var brands = await _brandRepository.GetByCategoryIdAsync(model.Product.CategoryId);
                model.Brands = brands.Select(b => new SelectListItem
                {
                    Value = b.BrandId.ToString(),
                    Text = b.Brand_Name
                });
            }
            else
            {
                model.Brands = Enumerable.Empty<SelectListItem>();
            }
        }

    }


}