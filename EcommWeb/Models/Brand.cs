using System.ComponentModel.DataAnnotations;

public class Brand
{
   // [Required]

    public int BrandId { get; set; }
   // [Required]

    public required string Brand_Name { get; set; }
    public int CategoryId { get; set; }
}