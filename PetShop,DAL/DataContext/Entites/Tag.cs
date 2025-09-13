namespace PetShop_DAL.DataContext.Entites;

public class Tag : TimeStample
{
    public string Name { get; set; } = null!;

    public ICollection<ProductTag> ProductTag { get; set; } = [];
}
