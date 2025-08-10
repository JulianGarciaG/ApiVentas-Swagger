using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sales.Shared.Entities;
using Ventas.API.Data;

namespace Ventas.API.Controllers
{
    [ApiController]
    [Route("/api/v1/product-categories")]
    public class ProductCategoryController : ControllerBase
    {
        private readonly DataContext _context;

        // Constructor que recibe el contexto de la base de datos y lo asigna a la propiedad _context
        public ProductCategoryController(DataContext context)
        {
            _context = context;
        }

        // Crear una relación entre Producto y Categoría
        [HttpPost]
        public async Task<IActionResult> CreateProductCategory(int productId, int categoryId)
        {
            // Verificar si Producto y Categoría existen en la base de datos
            var product = await _context.Products.FindAsync(productId);
            var category = await _context.Categories.FindAsync(categoryId);

            // Si no se encuentra el Producto o la Categoría, retorna un error 404
            if (product == null || category == null)
                return NotFound("Producto o Categoría no encontrados.");

            // Verificar si la relación entre el Producto y la Categoría ya existe
            if (await _context.ProductCategories.AnyAsync(pc => pc.pId == productId && pc.cId == categoryId))
                return BadRequest("La relación ya existe.");

            // Crear una nueva relación entre el Producto y la Categoría
            var productCategory = new ProductCategory
            {
                pId = productId,         // Asigna el id del producto ingresado en la columna productId
                cId = categoryId,        // Asigna el id de la categoria ingresada en la columna categoryId
                Product = product,       // Asigna el objeto completo del producto relacionado
                Category = category      // Asigna el objeto completo de la categoría relacionada
            };

            // Añadir la nueva relación a la base de datos y guardar los cambios
            _context.ProductCategories.Add(productCategory);
            await _context.SaveChangesAsync();

            // Retornar una respuesta de éxito
            return Ok("Relación creada con éxito.");
        }

        // Eliminar una relación entre Producto y Categoría
        [HttpDelete]
        public async Task<IActionResult> DeleteProductCategory(int productId, int categoryId)
        {
            // Buscar la relación entre el Producto y la Categoría
            var productCategory = await _context.ProductCategories
                .FirstOrDefaultAsync(pc => pc.pId == productId && pc.cId == categoryId);

            // Si no se encuentra la relación, retornar un error 404
            if (productCategory == null)
                return NotFound("Relación no encontrada.");

            // Eliminar la relación de la base de datos
            _context.ProductCategories.Remove(productCategory);
            await _context.SaveChangesAsync();

            // Retornar una respuesta de éxito
            return Ok("Relación eliminada con éxito.");
        }

        // Obtener categorías asociadas a un producto
        [HttpGet("by-product/{productId}")]
        public async Task<IActionResult> GetCategoriesByProduct(int productId)
        {
            // Obtener todas las categorías asociadas al producto especificado
            var categories = await _context.ProductCategories
                .Where(pc => pc.pId == productId)  // Filtra por el id del producto
                .Select(pc => pc.Category)         // Selecciona la categoría asociada
                .ToListAsync();                    // Convierte el resultado a una lista

            // Retornar las categorías obtenidas
            return Ok(categories);
        }

        // Obtener productos asociados a una categoría
        [HttpGet("by-category/{categoryId}")]
        public async Task<IActionResult> GetProductsByCategory(int categoryId)
        {
            // Obtener todos los productos asociados a la categoría especificada
            var products = await _context.ProductCategories
                .Where(pc => pc.cId == categoryId)  // Filtra por el id de la categoría
                .Select(pc => pc.Product)           // Selecciona el producto asociado
                .ToListAsync();                     // Convierte el resultado a una lista

            // Retornar los productos obtenidos
            return Ok(products);
        }
    }
}
