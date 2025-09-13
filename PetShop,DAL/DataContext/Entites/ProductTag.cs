namespace PetShop_DAL.DataContext.Entites;

public class  ProductTag : Entity
{
    public int ProductId { get; set; }

    public Product? Product { get; set; } = null!;
    public int TagId { get; set; }
    public Tag? Tag { get; set; } = null!;
}