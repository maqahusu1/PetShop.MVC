namespace PetShop_DAL.DataContext.Entites;

public class Category : TimeStample
{
    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public ICollection<Product> Products { get; set; } = [];
}
