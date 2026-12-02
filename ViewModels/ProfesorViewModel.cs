using ColegioCrud.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ColegioCrud.ViewModels
{
    public class ProfesorViewModel
    {

        public int ID { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "El número de teléfono es obligatorio.")]
        //[Range(1000000000, 9999999999, ErrorMessage = "El número de teléfono debe tener 10 dígitos.")]
        public int NumeroTelefono { get; set; }

        // Lista de Materias asignadas al profesor
        [Required(ErrorMessage = "Debe seleccionar al menos una materia.")]
        public List<int> MateriaIDs { get; set; }  // Lista de IDs de las materias asignadas

        // Lista de SelectListItems para mostrar en el DropDownList
        public List<SelectListItem> Materias { get; set; }
    }





}

