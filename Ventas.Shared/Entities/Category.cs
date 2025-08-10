using Sales.Shared.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Ventas.Shared.Entities
{
    // Clase que representa una categoría en el sistema
    public class Category
    {
        // Propiedad que representa el ID único de la categoría
        public int CategoryId { get; set; }

        // Propiedad que representa el nombre de la categoría
        [MaxLength(50)] // Limita la longitud del nombre a 50 caracteres
        [Display(Name = "Categoria")] // Establece el nombre visible para esta propiedad
        [Required(ErrorMessage = "el campo {0} es obligatorio")] // Indica que el campo es obligatorio
        public string Name { get; set; } = null!; // Se inicializa como null! para indicar que no puede ser nulo

        // Propiedad de navegación que representa la relación entre la categoría y los productos
        [JsonIgnore] // Esto se usa para evitar que la propiedad sea serializada en JSON, como en Swagger
        public ICollection<ProductCategory>? pc { get; set; } // Relación con la entidad ProductCategory

        // Propiedad que devuelve el número de productos asociados a esta categoría
        public int pcNumbers => pc == null ? 0 : pc.Count(); // Si pc es null, devuelve 0; si no, devuelve el conteo de elementos
    }
}
