using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EcommWeb.Models;
using EcommWeb.Repository.Interface;
using EcommWeb.Services;


public class ProductController : Controller
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IBrandRepository _brandRepository;
    private readonly IImageService _imageService;

    public ProductController(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IBrandRepository brandRepository,
        IImageService imageService)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _brandRepository = brandRepository;
        _imageService = imageService;
    }

    //// GET: Product/Add
    //[HttpGet]
    //public async Task<IActionResult> Add()
    //{
    //    var categories = await _categoryRepository.GetAllAsync();
    //    var model = new ProductViewModel
    //    {
    //        Categories = categories.Select(c => new SelectListItem
    //        {
    //            Value = c.CategoryId.ToString(),
    //            Text = c.Category_Name
    //        }),
    //        Brands = Enumerable.Empty<SelectListItem>(),
    //        Product = new Product()
    //    };

    //    ViewBag.IsEdit = false;
    //    return View("ProductForm", model); // Use shared view
    //}



    //// POST: Product/Add
    //public async Task<IActionResult> Add(ProductViewModel model, IFormFile ImageFile)
    //{
    //    bool hasError = false;

    //    // Validate required image
    //    if (ImageFile == null || ImageFile.Length == 0)
    //    {
    //        ModelState.AddModelError("ImageFile", "Please upload a product image.");
    //        hasError = true;
    //    }

    //    // Validate model state
    //    if (!ModelState.IsValid)
    //    {
    //        hasError = true;
    //    }

    //    // If any error found, reload dropdowns and return
    //    if (hasError)
    //    {
    //        await LoadDropdowns(model);
    //        return View(model);
    //    }

    //    // Upload image and save
    //    var imageUrl = await _imageService.UploadImageAsync(ImageFile);
    //    model.Product.ImageUrl = imageUrl;

    //    await _productRepository.AddProductAsync(model.Product);

    //    TempData["SuccessMessage"] = "Product added successfully!";
    //    return RedirectToAction("Index", "AdminPanel");
    //}


    // AJAX: Get brands based on category
    [HttpGet]
    public async Task<JsonResult> GetBrands(int categoryId)
    {
        var brands = await _brandRepository.GetByCategoryIdAsync(categoryId);

        if (brands == null || !brands.Any())
        {
            return Json(new { message = "No brands found" });
        }

        var result = brands.Select(b => new
        {
            id = b.BrandId,
            name = b.Brand_Name  // Use correct column
        });

        return Json(result);
    }


    //// Helper method to load dropdowns
    //private async Task LoadDropdowns(ProductViewModel model)
    //{
    //    var categories = await _categoryRepository.GetAllAsync();
    //    model.Categories = categories.Select(c => new SelectListItem
    //    {
    //        Value = c.CategoryId.ToString(),
    //        Text  = c.Category_Name  // instead of c.Name

    //    });

    //    if (model.Product.CategoryId != 0)
    //    {
    //        var brands = await _brandRepository.GetByCategoryIdAsync(model.Product.CategoryId);
    //        model.Brands = brands.Select(b => new SelectListItem
    //        {
    //            Value = b.BrandId.ToString(),
    //            Text = b.Brand_Name
    //        });
    //    }
    //    else
    //    {
    //        model.Brands = Enumerable.Empty<SelectListItem>();
    //    }
    //}




    //// GET: Product/Edit/5
    //[HttpGet]
    //public async Task<IActionResult> Edit(int id)
    //{
    //    var product = await _productRepository.GetProductByIdAsync(id);
    //    if (product == null) return NotFound();

    //    var categories = await _categoryRepository.GetAllAsync();
    //    var brands = await _brandRepository.GetByCategoryIdAsync(product.CategoryId);

    //    var model = new ProductViewModel
    //    {
    //        Product = product,
    //        Categories = categories.Select(c => new SelectListItem
    //        {
    //            Value = c.CategoryId.ToString(),
    //            Text = c.Category_Name
    //        }),
    //        Brands = brands.Select(b => new SelectListItem
    //        {
    //            Value = b.BrandId.ToString(),
    //            Text = b.Brand_Name
    //        })
    //    };

    //    ViewBag.IsEdit = true;
    //    return View("ProductForm", model); // Use shared view
    //}

    //// POST: Products/Edit/5
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Edit( ProductViewModel model, IFormFile newImage)
    //{
    //    //if (id != model.Product.Id)
    //    //    return BadRequest();

    //    if (model.ImageFile != null)
    //    {
    //        // Delete old image
    //        if (!string.IsNullOrEmpty(model.Product.ImageUrl))
    //        {
    //            _imageService.DeleteImage(model.Product.ImageUrl);
    //        }

    //        // Upload new image
    //        var newImageUrl = await _imageService.UploadImageAsync(model.ImageFile);
    //        model.Product.ImageUrl = newImageUrl;
    //    }

    //    // If no new image is uploaded, keep the existing one (ImageUrl remains unchanged)
    //    await _productRepository.UpdateProductAsync(model.Product);
    //    TempData["SuccessMessage"] = "Product Updated successfully!";
    //    return RedirectToAction("Index", "AdminPanel");
    //}






    // GET: Product/Upsert/{id?}
    [HttpGet]
    public async Task<IActionResult> Upsert(int? id)
    {
        var categories = await _categoryRepository.GetAllAsync();
        var model = new ProductViewModel
        {
            Categories = categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.Category_Name
            }),
            Brands = Enumerable.Empty<SelectListItem>(),
            Product = new Product()
        };

        if (id == null || id == 0)
        {
            // Add mode
            return View(model);
        }

        // Edit mode
        var product = await _productRepository.GetProductByIdAsync(id.Value);
        if (product == null)
            return NotFound();

        model.Product = product;
        var brands = await _brandRepository.GetByCategoryIdAsync(product.CategoryId);
        model.Brands = brands.Select(b => new SelectListItem
        {
            Value = b.BrandId.ToString(),
            Text = b.Brand_Name
        });

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upsert(ProductViewModel model, IFormFile? ImageFile,Product product)
    {
       // bool hasError = false;
        // If editing and no new image uploaded, restore old image URL
        if (model.Product.Id != 0 && (ImageFile == null || ImageFile.Length == 0))
        {
            var existingProduct = await _productRepository.GetProductByIdAsync(model.Product.Id);
            if (existingProduct != null)
            {
                model.Product.ImageUrl = existingProduct.ImageUrl;
            }
        }

        // If adding new product and no image uploaded, add error
        if (model.Product.Id == 0 && (ImageFile == null || ImageFile.Length == 0))
        {
            ModelState.AddModelError("ImageFile", "Please upload a product image.");
            //hasError = true;
        }

        // If new image uploaded, delete old image and upload new one
        if (ImageFile != null && ImageFile.Length > 0)
        {
            // Delete old image only if ImageUrl is not null or empty
            if (!string.IsNullOrEmpty(model.Product.ImageUrl))
            {
                _imageService.DeleteImage(model.Product.ImageUrl);
            }

            var imageUrl = await _imageService.UploadImageAsync(ImageFile);
            model.Product.ImageUrl = imageUrl;
        }

       // if (!ModelState.IsValid)
           // hasError = true;

        //if (hasError)
        //{
        //    await LoadDropdowns(model);
        //    return View(model);   // return here
        //}
        if (model.Product.Id == 0)
        {
            await _productRepository.AddProductAsync(model.Product);
            TempData["SuccessMessage"] = $"{product.Name} Added Successfully.";
            

        }
        else
        {
            var existingProduct = await _productRepository.GetProductByIdAsync(model.Product.Id);
            if (existingProduct == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction("Index", "AdminPanel");  
            }

            if (ImageFile == null || ImageFile.Length == 0)
            {
                model.Product.ImageUrl = existingProduct.ImageUrl;
            }

            await _productRepository.UpdateProductAsync(model.Product);
            TempData["SuccessMessage"] =  $"{product.Name} Updated Successfully!";
          
        }

        return RedirectToAction("Index", "AdminPanel"); 
    }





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
            model.Brands = [];
        }
    }


}







