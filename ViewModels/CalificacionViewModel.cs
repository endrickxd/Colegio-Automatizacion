using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ColegioCrud.ViewModels
{
    public class CalificacionViewModel
    {
        public int ID { get; set; }
        [Required(ErrorMessage = "El nombre del estudiante es obligatorio.")]

        public int EstudianteID { get; set; }
        [Required(ErrorMessage = "Debe ingresar una Asignatura")]
        public int MateriaID { get; set; }
        [Range(0, 100, ErrorMessage = "La puntuación debe estar entre 0 y 100.")]

        public int Puntuacion { get; set; }


        public IEnumerable<SelectListItem> Estudiantes { get; set; }
        public IEnumerable<SelectListItem> Materias { get; set; }





    }
}
