using Sales.Shared.Entities; // Usado para entidades de la aplicación (por ejemplo, Producto y Categoría).
using System.Diagnostics.Metrics; // Importa clases relacionadas con el monitoreo de métricas (no parece ser necesario en este código).
using Ventas.Shared.Entities; // Usado para las entidades de la aplicación, como ProductCategory.
namespace Ventas.API.Data
{
    // Esta clase se encarga de la inicialización de la base de datos.
    public class SeedDb
    {
        // Variable privada que contiene el contexto de la base de datos.
        private readonly DataContext _context;

        // Constructor de la clase SeedDb, donde se inyecta el contexto de la base de datos.
        public SeedDb(DataContext context)
        {
            _context = context;
        }

        // Método privado que se encarga de comprobar y agregar los datos iniciales si la base de datos está vacía.
        private async Task CheckCountriesAsync()
        {
            // Comenta el código para verificar si no existen datos en las tablas Categories y Products.
            // Si ambas tablas están vacías, crea y agrega datos predeterminados.
            // El código está comentado, por lo que no se ejecutará.
            //if (!_context.Categories.Any() && !_context.Products.Any())
            //{
            //    // Crear categorías
            //    var category1 = new Category { Name = "Bebidas" };
            //    var category2 = new Category { Name = "Snacks" };

            //    // Crear productos
            //    var product1 = new Product { Name = "Coca Cola" };
            //    var product2 = new Product { Name = "Doritos" };

            //    // Relacionar productos con categorías
            //    var productCategory1 = new ProductCategory
            //    {
            //        Product = product1,
            //        Category = category1
            //    };

            //    var productCategory2 = new ProductCategory
            //    {
            //        Product = product2,
            //        Category = category2
            //    };

            //    // Agregar a la base de datos
            //    _context.Categories.AddRange(category1, category2);
            //    _context.Products.AddRange(product1, product2);
            //    _context.ProductCategories.AddRange(productCategory1, productCategory2);

            //    // Guardar cambios en la base de datos
            //    await _context.SaveChangesAsync();
            //}
        }

        // Método público para inicializar la base de datos.
        public async Task SeedAsync()
        {
            // Asegura que la base de datos está creada antes de proceder.
            await _context.Database.EnsureCreatedAsync();

            // Llama al método para comprobar y agregar datos predeterminados.
            await CheckCountriesAsync();
        }
    }
}
