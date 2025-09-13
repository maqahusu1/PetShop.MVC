using Petshop_DAL.DataContext;
using Petshop_DAL.DataContext.Entities;
using Petshop_DAL.Repositories.Contracts;
using PetShop.DAL.Repositories;
using PetShop_DAL.DataContext;
using PetShop_DAL.DataContext.Entites;
using PetShop_DAL.Repositories.Contracts;

namespace Petshop.DAL.Repositories;

public class ProductRepository : EfCoreRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }
}