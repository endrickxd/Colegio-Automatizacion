using System.ComponentModel.DataAnnotations;

namespace ColegioCrud.Models
{
    public class ProfesorMateria
    {

        [Key]
        public int ID { get; set; }

        public int ProfesorID { get; set; }
        public Profesor Profesor { get; set; }

        public int MateriaID { get; set; }
        public Materia Materia { get; set; }


    }
}
