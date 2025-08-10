using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ventas.API.Data;
using Ventas.Shared.Entities;

namespace Ventas.API.Controllers
{
    [ApiController]
    [Route("/api/v1/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly DataContext _context;

        // Constructor que recibe el contexto de la base de datos y lo asigna a la propiedad _context
        public CategoriesController(DataContext context)
        {
            _context = context;
        }

        // Actualizar una categoría existente en la base de datos
        [HttpPut]
        public async Task<ActionResult> PutAsyc(Category category)
        {
            // Actualiza la categoría con los nuevos datos proporcionados
            _context.Update(category);
            await _context.SaveChangesAsync();

            // Retorna la categoría actualizada
            return Ok(category);
        }

        // Eliminar una categoría por su ID
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteAsyc(int id)
        {
            // Elimina la categoría de la base de datos usando el ID de la categoría
            var afectedRows = await _context.Categories.Where(x => x.CategoryId == id).ExecuteDeleteAsync();

            // Si no se ha eliminado ninguna categoría, retorna un error 404
            if (afectedRows == 0)
            {
                return NotFound();
            }

            // Retorna una respuesta de éxito sin contenido
            return NoContent();
        }

        // Obtener todas las categorías de la base de datos
        [HttpGet]
        public async Task<ActionResult> GetAsyn()
        {
            // Obtiene todas las categorías y las retorna como respuesta
            return Ok(await _context.Categories.ToListAsync());
        }

        // Crear una nueva categoría en la base de datos
        [HttpPost]
        public async Task<ActionResult> PostAsyn(Category category)
        {
            // Añade la nueva categoría a la base de datos
            _context.Add(category);
            await _context.SaveChangesAsync();

            // Retorna la categoría recién creada
            return Ok(category);
        }
    }
}
