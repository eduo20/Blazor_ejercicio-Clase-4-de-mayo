using System.ComponentModel.DataAnnotations;

namespace Blazor_ejercicio.Models
{
    public class Carro
    {
        [Required(ErrorMessage = "La placa es obligatoria")]
        [RegularExpression(@"^[A-Z]{3}-\d{3}$", ErrorMessage = "Formato de placa inválido (Ej: ABC-123)")]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "La marca es obligatoria")]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "El modelo/año es obligatorio")]
        [Range(1900, 2027, ErrorMessage = "Año fuera de rango")]
        public int Modelo { get; set; } = DateTime.Now.Year;

        [Required(ErrorMessage = "El color es obligatorio")]
        public string Color { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe asignar un dueño")]
        public string NitDueño { get; set; } = string.Empty;
    }
}
