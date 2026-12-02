using System.ComponentModel.DataAnnotations;

namespace ColegioCrud.Models
{
    public class Calificacion
    {


        [Key]
        public int ID { get; set; }
        [Required(ErrorMessage = "El nombre del estudiante es obligatorio.")]

        public int EstudianteID { get; set; }
        [Required( ErrorMessage = "Debe ingresar una Asignatura")]
        public int MateriaID { get; set; }

        //[Range(0, 100, ErrorMessage = "La puntuación debe estar entre 0 y 100.")]

        public int Puntuacion { get; set; }

        public string Literal {

            get
            {
                if (Puntuacion >= 90) return "A";
                if (Puntuacion >= 80) return "B";
                if (Puntuacion >= 70) return "C";
                return "F";
            }



        }

        // Relación muchos a uno con Estudiante
        public Estudiante Estudiante { get; set; }
        public Materia Materia { get; set; }


    }
}
