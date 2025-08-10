using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Sales.Shared.Entities
{
    // Clase que representa un producto en el sistema
    public class Product
    {
        // Propiedad que representa el ID único del producto
        public int ProductId { get; set; }

        // Propiedad que representa el nombre del producto
        [MaxLength(100)] // Limita la longitud del nombre del producto a 100 caracteres
        [Display(Name = "Producto")] // Establece el nombre visible para esta propiedad
        [Required(ErrorMessage = "El campo {0} es obligatorio")] // Indica que el campo es obligatorio
        public string Name { get; set; } = null!; // Se inicializa como null! para indicar que no puede ser nulo

        // Propiedad de navegación que representa la relación entre el producto y las categorías
        [JsonIgnore] // Esto se usa para evitar que la propiedad sea serializada en JSON, como en Swagger
        public ICollection<ProductCategory>? pc { get; set; } // Relación con la entidad ProductCategory

        // Propiedad que devuelve el número de categorías asociadas a este producto
        public int pcNumbers => pc == null ? 0 : pc.Count(); // Si pc es null, devuelve 0; si no, devuelve el conteo de elementos
    }
}
