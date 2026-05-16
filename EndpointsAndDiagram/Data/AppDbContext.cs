using EndpointsAndDiagram.Models;
using Microsoft.EntityFrameworkCore;

namespace EndpointsAndDiagram.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<PC> PCs { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PC>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Weight).HasColumnType("float(5)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<ComponentType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Abbreviation).IsRequired().HasMaxLength(30);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<ComponentManufacturer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Abbreviation).IsRequired().HasMaxLength(30);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(300);
            entity.Property(e => e.FoundationDate).HasColumnType("date");
        });

        modelBuilder.Entity<Component>(entity =>
        {
            entity.HasKey(e => e.Code);
            entity.Property(e => e.Code).HasColumnType("char(10)");
            entity.Property(e => e.Name).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Description).HasColumnType("nvarchar(max)");

            entity.HasOne(d => d.Manufacturer)
                .WithMany(p => p.Components)
                .HasForeignKey(d => d.ComponentManufacturersId);

            entity.HasOne(d => d.Type)
                .WithMany(p => p.Components)
                .HasForeignKey(d => d.ComponentTypesId);
        });

        modelBuilder.Entity<PCComponent>(entity =>
        {
            entity.HasKey(e => new { e.PCId, e.ComponentCode });
            entity.Property(e => e.ComponentCode).HasColumnType("char(10)");

            entity.HasOne(d => d.PC)
                .WithMany(p => p.PCComponents)
                .HasForeignKey(d => d.PCId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Component)
                .WithMany(p => p.PCComponents)
                .HasForeignKey(d => d.ComponentCode);
        });

        modelBuilder.Entity<ComponentType>().HasData(new List<ComponentType>()
        {
            new ComponentType() { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType() { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType() { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        });

        modelBuilder.Entity<ComponentManufacturer>().HasData(new List<ComponentManufacturer>()
        {
            new ComponentManufacturer() { Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = DateTime.Parse("1969-05-01") },
            new ComponentManufacturer() { Id = 2, Abbreviation = "NV", FullName = "NVIDIA Corporation", FoundationDate = DateTime.Parse("1993-04-05") },
            new ComponentManufacturer() { Id = 3, Abbreviation = "COR", FullName = "Corsair Gaming Inc.", FoundationDate = DateTime.Parse("1994-01-01") }
        });

        modelBuilder.Entity<Component>().HasData(new List<Component>()
        {
            new Component() { Code = "CPU0000001", Name = "Ryzen 7 7800X3D", Description = "8-core gaming processor", ComponentManufacturersId = 1, ComponentTypesId = 1 },
            new Component() { Code = "GPU0000001", Name = "RTX 4080 Super", Description = "High-end gaming graphics card", ComponentManufacturersId = 2, ComponentTypesId = 2 },
            new Component() { Code = "RAM0000001", Name = "Corsair Vengeance DDR5", Description = "16GB module", ComponentManufacturersId = 3, ComponentTypesId = 3 }
        });

        modelBuilder.Entity<PC>().HasData(new List<PC>()
        {
            new PC() { Id = 1, Name = "Gaming Beast X", Weight = 12.5f, Warranty = 36, CreatedAt = DateTime.Parse("2026-05-08T09:00:00"), Stock = 5 },
            new PC() { Id = 2, Name = "Office Mini Pro", Weight = 4.2f, Warranty = 24, CreatedAt = DateTime.Parse("2026-04-15T13:30:00"), Stock = 12 },
            new PC() { Id = 3, Name = "Home Media Center", Weight = 8.0f, Warranty = 12, CreatedAt = DateTime.Parse("2026-05-10T10:00:00"), Stock = 2 }
        });

        modelBuilder.Entity<PCComponent>().HasData(new List<PCComponent>()
        {
            new PCComponent() { PCId = 1, ComponentCode = "CPU0000001", Amount = 1 },
            new PCComponent() { PCId = 1, ComponentCode = "GPU0000001", Amount = 1 },
            new PCComponent() { PCId = 1, ComponentCode = "RAM0000001", Amount = 2 }
        });

        base.OnModelCreating(modelBuilder);
    }
}