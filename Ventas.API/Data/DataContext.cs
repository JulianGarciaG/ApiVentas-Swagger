using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Sales.Shared.Entities;
using Ventas.Shared.Entities;

namespace Ventas.API.Data
{
    public class DataContext : DbContext
    {
        // Constructor de DataContext donde se pasan las opciones de configuración
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        // DbSet para cada entidad que se utilizará en la base de datos.
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }

       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          
            base.OnModelCreating(modelBuilder);

            // Configuración adicional para asegurar que el nombre de los productos sea único
            modelBuilder.Entity<Product>().HasIndex(x => x.Name).IsUnique();

            // Configuración adicional para asegurar que el nombre de las categorías sea único
            modelBuilder.Entity<Category>().HasIndex(x => x.Name).IsUnique();

            // Configuración para hacer que la combinación de pId y cId en ProductCategory sea única
            modelBuilder.Entity<ProductCategory>().HasIndex("pId", "cId").IsUnique();
        }
    }
}

