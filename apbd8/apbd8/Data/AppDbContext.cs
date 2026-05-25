using apbd8.Entities;
using Microsoft.EntityFrameworkCore;

namespace apbd8.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<PC> PCs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComponentManufacturer>().HasData(new List<ComponentManufacturer>
        {
            new ComponentManufacturer
            {
                Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices",
                FoundationDate = new DateTime(1969, 5, 1)
            },
            new ComponentManufacturer
            {
                Id = 2, Abbreviation = "NV", FullName = "NVIDIA Corp",
                FoundationDate = new DateTime(1993, 4, 5)
            },
            new ComponentManufacturer
            {
                Id = 3, Abbreviation = "COR", FullName = "Corsair Gaming",
                FoundationDate = new DateTime(1994, 1, 1)
            }
        });

        modelBuilder.Entity<ComponentType>().HasData(new List<ComponentType>
        {
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        });

        modelBuilder.Entity<Component>().HasData(new List<Component>
        {
            new Component
            {
                Code = "12345", Name = "Ryzen 7",
                Description = "Very cool gaming processor",
                ComponentManufacturersId = 1, ComponentTypesId = 1
            },
            new Component
            {
                Code = "4321", Name = "RTX 4080ti",
                Description = "High end graphics card",
                ComponentManufacturersId = 2, ComponentTypesId = 2
            },
            new Component
            {
                Code = "55555", Name = "DDR5 16GB",
                Description = "RAM very expensive now",
                ComponentManufacturersId = 3, ComponentTypesId = 3
            }
        });

        modelBuilder.Entity<PC>().HasData(new List<PC>
        {
            new PC
            {
                Id = 1, Name = "SuperComputer", Weight = 12.5, Warranty = 36,
                CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Stock = 5
            },
            new PC
            {
                Id = 2, Name = "OfficeComputer", Weight = 4.2, Warranty = 24,
                CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Stock = 12
            },
            new PC
            {
                Id = 3, Name = "WorkstationComputer", Weight = 9.8, Warranty = 48,
                CreatedAt = new DateTime(2026, 3, 1, 10, 0, 0), Stock = 3
            }
        });

        modelBuilder.Entity<PCComponent>().HasData(new List<PCComponent>
        {
            new PCComponent { PCId = 1, ComponentCode = "12345", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "4321", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "55555", Amount = 2 },
            new PCComponent { PCId = 2, ComponentCode = "12345", Amount = 1 },
            new PCComponent { PCId = 2, ComponentCode = "55555", Amount = 1 }
        });

        base.OnModelCreating(modelBuilder);
    }
}
