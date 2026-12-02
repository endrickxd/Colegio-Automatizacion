using System.ComponentModel.DataAnnotations;

namespace ColegioCrud.ViewModels
{
    public class AsistenciaViewModel
    {


        public int EstudianteID { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public bool Presente { get; set; }
        public DateTime Fecha { get; set; }




    }
}
