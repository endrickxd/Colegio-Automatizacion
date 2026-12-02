using ColegioCrud.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.Xml;

namespace ColegioCrud.DBContext
{
    public class DBContextColegio : DbContext
    {



        public DBContextColegio(DbContextOptions<DBContextColegio> options) : base(options)  //Constructor
        {


        }
        public DbSet<Estudiante> Estudiantes { get; set; }

        public DbSet<Calificacion> Calificaciones { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }
        public DbSet<Materia> Materias { get; set; } //Nuestro DbSet para representar nuestra tabla en la base de datos.
        public DbSet<Profesor> Profesor { get; set; }
        public DbSet<ProfesorMateria> ProfesorMaterias { get; set; }






    }
}
