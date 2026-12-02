using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace ColegioCrud.Models
{
    public class Profesor
    {



        [Key]
        public int ID { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int NumeroTelefono { get; set; }
        public int MateriaID { get; set; }

        // Relación con Materia a través de la tabla intermedia ProfesorMateria
        public ICollection<ProfesorMateria> ProfesorMaterias { get; set; }














    }
}
