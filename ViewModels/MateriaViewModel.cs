using ColegioCrud.Models;

namespace ColegioCrud.ViewModels
{
    public class MateriaViewModel
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public List<int> ProfesorIds { get; set; } = new List<int>();
        public List<Profesor> ProfesoresDisponibles { get; set; }
    }
}
