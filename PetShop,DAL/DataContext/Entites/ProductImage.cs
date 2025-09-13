namespace PetShop_DAL.DataContext.Entites;

public class ProductImage : TimeStample
{
    public string ImageName { get; set; } = null!;

    public int ProductId { get; set; }
}