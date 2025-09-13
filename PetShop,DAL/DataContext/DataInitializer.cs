using Microsoft.EntityFrameworkCore;


namespace PetShop_DAL.DataContext;

public class DataInitializer
{
    private readonly AppDbContext _dbContext;

    public DataInitializer(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task InitializeAsync()
    {
        await _dbContext.Database.MigrateAsync();
    }
}