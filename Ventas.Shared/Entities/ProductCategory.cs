using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ventas.Shared.Entities; // Importa las entidades compartidas del proyecto

namespace Sales.Shared.Entities
{
    // Clase que representa la relación entre un Producto y una Categoría
    public class ProductCategory
    {
        // Propiedad que representa el ID único de la relación entre Producto y Categoría
        public int Id { get; set; }

        // Propiedad de navegación que representa la relación con la entidad Producto
        public Product? Product { get; set; } = null!; // Producto asociado a esta relación (puede ser nulo)

        // Propiedad de navegación que representa la relación con la entidad Categoría
        public Category? Category { get; set; } = null!; // Categoría asociada a esta relación (puede ser nulo)

        // Propiedad que representa el ID del Producto en la relación
        public int pId { get; set; } // Clave foránea que se refiere al Producto

        // Propiedad que representa el ID de la Categoría en la relación
        public int cId { get; set; } // Clave foránea que se refiere a la Categoría
    }
}
