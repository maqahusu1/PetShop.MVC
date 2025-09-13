namespace PetShop_DAL.DataContext.Entites;

public class Product : TimeStample
{
    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? AdditionalInformation { get; set; } 
    public decimal Price { get; set; }

    public string CoverImageName { get; set; } = null!;

    public int CategoryId { get; set; }

    // Navigation Property
    public Category? Category { get; set; } = null!;

    public ICollection<ProductImage> Images { get; set; } = [];
    public ICollection<ProductTag> ProductTag { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
