using CodeFirstt.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstt.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext() { }
    public AppDbContext(DbContextOptions options) : base(options) { }
    
public DbSet<PC> PCs { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentManufacture> ComponentManufactures { get; set; }
    
protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}