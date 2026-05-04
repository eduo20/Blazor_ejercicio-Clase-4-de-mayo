using System.ComponentModel.DataAnnotations;

namespace Blazor_ejercicio.Models
{
    public class Cliente
    {
        [Required(ErrorMessage = "El NIT es obligatorio")]
        [StringLength(13, ErrorMessage = "El nit debe tener 13 caracteres")]
        public string CustomerName { get; set; }
        [StringLength(13, ErrorMessage = "El NIT no puede exceder los 13 caracteres")]
        public string Nit { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(50, ErrorMessage = "El apellido no puede exceder los 50 caracteres")]
        public string Apellido { get; set; } = string.Empty;
    }
}
