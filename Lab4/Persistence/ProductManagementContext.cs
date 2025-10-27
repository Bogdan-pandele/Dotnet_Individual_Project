using Lab4.Features;
using Microsoft.EntityFrameworkCore;
using Lab4.Features.Products;

namespace Lab4.Persistence;

public class ProductManagementContext(DbContextOptions<ProductManagementContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
}