using System.ComponentModel.DataAnnotations;

namespace RegistroDeTareas.Models
{
    public class Tareas
    {
        [Key]
        public int id { get; set; }

        [Required]
        [StringLength(100)]
        public required string TituloTarea { get; set; }

        [Required]
        [StringLength(100)]
        public required string DescripcionTarea { get; set; }

        [Required]
        public required DateOnly FechaInicio { get; set; }

        [Required]
        public required Boolean Estado { get; set; } = false;
    }

}
