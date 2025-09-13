using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PetShop_DAL.DataContext.Entites;

namespace PetShop_DAL.DataContext;

internal class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<ProductImage> ProductImages { get; set; } = null!;
    public DbSet<ProductTag> ProductTags { get; set; } = null!;
    public DbSet<Review> Reviews { get; set; } = null!;
    public DbSet<AppUser> AppUsers { get; set; } = null!;

    public DbSet<Tag> Tags { get; set; } = null!;
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Product>()
           .Property(p => p.Price)
           .HasPrecision(18, 4);
        base.OnModelCreating(builder);
       
    }


}
