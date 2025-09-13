using PetShop_DAL.DataContext;
using PetShop_DAL.DataContext.Entites;
using PetShop_DAL.Repositories.Contracts;
using PetShop_DAL.DataContext;
using PetShop_DAL.DataContext.Entites;
using PetShop_DAL.Repositories.Contracts;

namespace PetShop.DAL.Repositories;

public class CategoryRepository : EfCoreRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }

    //public override Task CreateAsync(Category entity)
    //{
    //    entity.CreatedAt = DateTime.UtcNow.AddHours(4);

    //    return base.CreateAsync(entity);
    //}

    //override public Task UpdateAsync(Category entity)
    //{
    //    entity.UpdatedAt = DateTime.UtcNow.AddHours(4);
    //    return base.UpdateAsync(entity);
    //}
}