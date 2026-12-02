using System.ComponentModel.DataAnnotations;

namespace ColegioCrud.Models
{
    public class Asistencia
    {

        [Key]
        public int ID { get; set; }
        public int EstudianteID { get; set; }

        public DateTime Fecha { get; set; }
        public bool Presente { get; set; }


        // Relación muchos a uno con Estudiante
        public Estudiante Estudiante { get; set; }

    }
}
