
using System.ComponentModel.DataAnnotations;

namespace ColegioCrud.Models
{
    public class Materia
    {
        [Key]
        public int ID { get; set; }
      
        [Required(ErrorMessage = "El nombre de la materia es obligatorio")]

        public string Nombre { get; set; }

        // Relación con Profesor a través de la tabla intermedia ProfesorMateria
        public ICollection<ProfesorMateria> ProfesorMaterias { get; set; } = new List<ProfesorMateria>();




    }
}
