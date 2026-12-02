using ColegioCrud.DBContext;
using ColegioCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ColegioCrud.ViewModels;

namespace ColegioCrud.Controllers
{


    public class AsistenciasController : Controller
    {
        private readonly DBContextColegio _context;

        public AsistenciasController(DBContextColegio context)
        {
            _context = context;
        }

        // GET: Asistencias
        public async Task<IActionResult> Index(DateTime? fecha)
        {
            if (fecha == null)
            {
                fecha = DateTime.Today;
            }

            var estudiantes = await _context.Estudiantes.ToListAsync();
            var asistencias = await _context.Asistencias
                .Where(a => a.Fecha == fecha)
                .ToListAsync();

            var model = estudiantes.Select(e => new AsistenciaViewModel
            {
                EstudianteID = e.ID,
                Nombre = e.Nombre,
                Apellido = e.Apellido,
                Presente = asistencias.Any(a => a.EstudianteID == e.ID && a.Presente)
            }).ToList();

            ViewBag.Fecha = fecha.Value.ToString("yyyy-MM-dd");
            return View(model);
        }

        // POST: Asistencias
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(DateTime fecha, List<AsistenciaViewModel> model)
        {
            foreach (var item in model)
            {
                var asistencia = await _context.Asistencias
                    .FirstOrDefaultAsync(a => a.EstudianteID == item.EstudianteID && a.Fecha == fecha);

                if (asistencia == null)
                {
                    asistencia = new Asistencia
                    {
                        EstudianteID = item.EstudianteID,
                        Fecha = fecha,
                        Presente = item.Presente
                    };
                    _context.Asistencias.Add(asistencia);
                }
                else
                {
                    asistencia.Presente = item.Presente;
                    _context.Asistencias.Update(asistencia);
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { fecha });
        }

        // GET: Asistencias/Historial
        public async Task<IActionResult> Historial()
        {
            var asistencias = await _context.Asistencias
                .Include(a => a.Estudiante)
                .OrderByDescending(a => a.Fecha)
                .ToListAsync();
            return View(asistencias);
        }
    }
}

