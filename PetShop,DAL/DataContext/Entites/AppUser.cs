using Microsoft.AspNetCore.Identity;


namespace PetShop_DAL.DataContext.Entites;

public class AppUser : IdentityUser
{
    public string? FullName { get; set; }

    public string? ProfileImageName { get; set; }
    public ICollection<Review> Reviews { get; set; } = [];
}
