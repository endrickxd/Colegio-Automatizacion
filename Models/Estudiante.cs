using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ColegioCrud.Models
{
    public class Estudiante
    {




        [Key]
        public int ID { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }

        // Relación uno a muchos con Calificaciones
        public ICollection<Calificacion> Calificaciones { get; set; } = new List<Calificacion>();


        // Relación uno a muchos con Asistencia
        public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();

        // Propiedad calculada para el nombre completo
        public string NombreCompleto => $"{Nombre} {Apellido}";




    }
}
