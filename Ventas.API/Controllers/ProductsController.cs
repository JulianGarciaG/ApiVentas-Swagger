using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sales.Shared.Entities;
using Ventas.API.Data;
using Ventas.Shared.Entities;

namespace Sales.API.Controllers
{
    [ApiController]
    [Route("/api/v1/products")]
    public class ProductsController : ControllerBase
    {
        private readonly DataContext _context;

        // Constructor que recibe el contexto de la base de datos y lo asigna a la propiedad _context
        public ProductsController(DataContext context)
        {
            _context = context;
        }

        // Obtener todos los productos de la base de datos
        [HttpGet]
        public async Task<ActionResult> GetAsync()
        {
            // Obtiene todos los productos y los retorna como respuesta
            return Ok(await _context.Products.ToListAsync());
        }

        // Actualizar un producto existente en la base de datos
        [HttpPut]
        public async Task<ActionResult> PutAsync(Product product)
        {
            // Actualiza el producto con los nuevos datos proporcionados
            _context.Update(product);
            await _context.SaveChangesAsync();

            // Retorna el producto actualizado
            return Ok(product);
        }

        // Eliminar un producto por su ID
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            // Elimina el producto de la base de datos usando el ID del producto
            var afectedRows = await _context.Products.Where(x => x.ProductId == id).ExecuteDeleteAsync();

            // Si no se ha eliminado ningún producto, retorna un error 404
            if (afectedRows == 0)
            {
                return NotFound();
            }

            // Retorna una respuesta de éxito sin contenido
            return NoContent();
        }

        // Crear un nuevo producto en la base de datos
        [HttpPost]
        public async Task<ActionResult> PostAsyn(Product product)
        {
            // Añade el nuevo producto a la base de datos
            _context.Add(product);
            await _context.SaveChangesAsync();

            // Retorna el producto recién creado
            return Ok(product);
        }
    }
}
