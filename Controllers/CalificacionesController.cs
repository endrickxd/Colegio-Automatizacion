using ColegioCrud.DBContext;
using ColegioCrud.Models;
using ColegioCrud.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

public class CalificacionesController : Controller
{

    
    private readonly DBContextColegio _context;

    public CalificacionesController(DBContextColegio context)
    {
        _context = context;
    }

    // GET: Calificaciones
    public async Task<IActionResult> Index()
    {
        var calificaciones = await _context.Calificaciones
            .Include(c => c.Estudiante)
            .Include(c => c.Materia)
            .ToListAsync();
        return View(calificaciones);
    }





    // GET: Calificaciones/Create
    public IActionResult Create()
    {
        var viewModel = new CalificacionViewModel
        {
            Estudiantes = _context.Estudiantes.Select(e => new SelectListItem
            {
                Value = e.ID.ToString(),
                Text = $"{e.Nombre} {e.Apellido}"
            }).ToList(),
            Materias = _context.Materias.Select(m => new SelectListItem
            {
                Value = m.ID.ToString(),
                Text = m.Nombre
            }).ToList()
        };
        return View(viewModel);
    }

    // POST: Calificaciones/Create



    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CalificacionViewModel viewModel)
    {

        // Excluir la validación de la propiedad Materias
        ModelState.Remove("Materias");
        ModelState.Remove("Estudiantes");

        if (ModelState.IsValid)
        {
            try
            {
                var calificacion = new Calificacion
                {
                    EstudianteID = viewModel.EstudianteID,
                    MateriaID = viewModel.MateriaID,
                    Puntuacion = viewModel.Puntuacion
                };

                _context.Add(calificacion);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Hubo un error al guardar la calificación. Detalles: " + ex.Message);
            }
        }

        viewModel.Estudiantes = _context.Estudiantes.Select(e => new SelectListItem
        {
            Value = e.ID.ToString(),
            Text = $"{e.Nombre} {e.Apellido}"
        }).ToList();

        viewModel.Materias = _context.Materias.Select(m => new SelectListItem
        {
            Value = m.ID.ToString(),
            Text = m.Nombre
        }).ToList();

        return View(viewModel);
    }



    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var calificacion = await _context.Calificaciones.FindAsync(id);
        if (calificacion == null)
        {
            return NotFound();
        }

        var viewModel = new CalificacionViewModel
        {
            ID = calificacion.ID,
            EstudianteID = calificacion.EstudianteID,
            MateriaID = calificacion.MateriaID,
            Puntuacion = calificacion.Puntuacion,
            Estudiantes = _context.Estudiantes.Select(e => new SelectListItem
            {
                Value = e.ID.ToString(),
                Text = $"{e.Nombre} {e.Apellido}"
            }).ToList(),
            Materias = _context.Materias.Select(m => new SelectListItem
            {
                Value = m.ID.ToString(),
                Text = m.Nombre
            }).ToList()
        };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
   public async Task<IActionResult> Edit(int id, CalificacionViewModel viewModel)
{

        ModelState.Remove("Materias");
        ModelState.Remove("Estudiantes");

        if (id != viewModel.ID)
    {
        return NotFound();
    }

    if (ModelState.IsValid)
    {
        try
        {
            var calificacion = await _context.Calificaciones.FindAsync(id);
            if (calificacion == null)
            {
                return NotFound();
            }

            calificacion.EstudianteID = viewModel.EstudianteID;
            calificacion.MateriaID = viewModel.MateriaID;
            calificacion.Puntuacion = viewModel.Puntuacion;

            _context.Update(calificacion);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CalificacionExists(viewModel.ID))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        return RedirectToAction(nameof(Index));
    }
    viewModel.Estudiantes = _context.Estudiantes.Select(e => new SelectListItem
    {
        Value = e.ID.ToString(),
        Text = $"{e.Nombre} {e.Apellido}"
    }).ToList();
    viewModel.Materias = _context.Materias.Select(m => new SelectListItem
    {
        Value = m.ID.ToString(),
        Text = m.Nombre
    }).ToList();
    return View(viewModel);
}
    // GET: Calificaciones/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var calificacion = await _context.Calificaciones
            .Include(c => c.Estudiante)
            .Include(c => c.Materia)
            .FirstOrDefaultAsync(m => m.ID == id);
        if (calificacion == null)
        {
            return NotFound();
        }

        var calificacionViewModel = new CalificacionViewModel
        {
            ID = calificacion.ID,
            EstudianteID = calificacion.EstudianteID,
            MateriaID = calificacion.MateriaID,
            Puntuacion = calificacion.Puntuacion
        };

        return View(calificacionViewModel);
    }

    // GET: Calificaciones/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var calificacion = await _context.Calificaciones
            .Include(c => c.Estudiante)
            .Include(c => c.Materia)
            .FirstOrDefaultAsync(m => m.ID == id);
        if (calificacion == null)
        {
            return NotFound();
        }

        var calificacionViewModel = new CalificacionViewModel
        {
            ID = calificacion.ID,
            EstudianteID = calificacion.EstudianteID,
            MateriaID = calificacion.MateriaID,
            Puntuacion = calificacion.Puntuacion
        };

        return View(calificacionViewModel);
    }

    // POST: Calificaciones/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var calificacion = await _context.Calificaciones.FindAsync(id);
        _context.Calificaciones.Remove(calificacion);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CalificacionExists(int id)
    {
        return _context.Calificaciones.Any(e => e.ID == id);
    }
}
