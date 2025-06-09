using EcommWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

public class ProductViewModel
{
    public Product Product { get; set; } = new Product();
    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Brands { get; set; } = Enumerable.Empty<SelectListItem>();

    public IFormFile? ImageFile { get; set; }


    //public string ImageUrl { get; set; } // stores current image path

    //public bool IsEdit { get; set; }
}
