using ColegioCrud.DBContext;
using ColegioCrud.Models;
using ColegioCrud.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

public class ProfesoresController : Controller
{
    private readonly DBContextColegio _context;

    public ProfesoresController(DBContextColegio context)
    {
        _context = context;
    }

    // GET: Profesores
    public async Task<IActionResult> Index()
    {
        var profesores = await _context.Profesor
            .Include(p => p.ProfesorMaterias)
            .ThenInclude(pm => pm.Materia)
            .ToListAsync();
        return View(profesores);
    }

    // GET: Profesores/Create
    public IActionResult Create()
    {
        var viewModel = new ProfesorViewModel
        {
            Materias = _context.Materias.Select(m => new SelectListItem
            {
                Value = m.ID.ToString(),
                Text = m.Nombre
            }).ToList()
        };
        return View(viewModel);
    }

    // POST: Profesores/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProfesorViewModel viewModel)
    {
        // Excluir la validación de la propiedad Materias
        ModelState.Remove("Materias");

        if (ModelState.IsValid)
        {
            var profesor = new Profesor
            {
                Nombre = viewModel.Nombre,
                Apellido = viewModel.Apellido,
                FechaNacimiento = viewModel.FechaNacimiento,
                NumeroTelefono = viewModel.NumeroTelefono 
            };

            _context.Add(profesor);
            await _context.SaveChangesAsync();

            foreach (var materiaID in viewModel.MateriaIDs)
            {
                var profesorMateria = new ProfesorMateria
                {
                    ProfesorID = profesor.ID,
                    MateriaID = materiaID
                };
                _context.Add(profesorMateria);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        viewModel.Materias = _context.Materias.Select(m => new SelectListItem
        {
            Value = m.ID.ToString(),
            Text = m.Nombre
        }).ToList();
        return View(viewModel);
    }

    // GET: Profesores/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var profesor = await _context.Profesor
            .Include(p => p.ProfesorMaterias)
            .FirstOrDefaultAsync(p => p.ID == id);

        if (profesor == null)
        {
            return NotFound();
        }

        var viewModel = new ProfesorViewModel
        {
            ID = profesor.ID,
            Nombre = profesor.Nombre,
            Apellido = profesor.Apellido,
            FechaNacimiento = profesor.FechaNacimiento,
            NumeroTelefono = profesor.NumeroTelefono,
            MateriaIDs = profesor.ProfesorMaterias.Select(pm => pm.MateriaID).ToList(),
            Materias = _context.Materias.Select(m => new SelectListItem
            {
                Value = m.ID.ToString(),
                Text = m.Nombre
            }).ToList()
        };

        return View(viewModel);
    }

    // GET: Profesores/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var profesor = await _context.Profesor
            .FirstOrDefaultAsync(m => m.ID == id);

        if (profesor == null)
        {
            return NotFound();
        }

        return View(profesor);
    }

    // POST: Profesores/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProfesorViewModel viewModel)
    {
        ModelState.Remove("Materias");



        if (id != viewModel.ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var profesor = await _context.Profesor
                    .Include(p => p.ProfesorMaterias)
                    .FirstOrDefaultAsync(p => p.ID == id);

                if (profesor == null)
                {
                    return NotFound();
                }

                profesor.Nombre = viewModel.Nombre;
                profesor.Apellido = viewModel.Apellido;
                profesor.FechaNacimiento = viewModel.FechaNacimiento;
                profesor.NumeroTelefono = viewModel.NumeroTelefono;

                // Actualizar las materias asignadas
                var materiasExistentes = profesor.ProfesorMaterias.ToList();
                foreach (var materia in materiasExistentes)
                {
                    _context.ProfesorMaterias.Remove(materia);
                }

                foreach (var materiaID in viewModel.MateriaIDs)
                {
                    var profesorMateria = new ProfesorMateria
                    {
                        ProfesorID = profesor.ID,
                        MateriaID = materiaID
                    };
                    _context.ProfesorMaterias.Add(profesorMateria);
                }

                _context.Update(profesor);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProfesorExists(viewModel.ID))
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

        viewModel.Materias = _context.Materias.Select(m => new SelectListItem
        {
            Value = m.ID.ToString(),
            Text = m.Nombre
        }).ToList();
        return View(viewModel);
    }

    // GET: Profesor/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var profesor = await _context.Profesor
            .Include(p => p.ProfesorMaterias)
            .ThenInclude(pm => pm.Materia)
            .FirstOrDefaultAsync(p => p.ID == id);

        if (profesor == null)
        {
            return NotFound();
        }

        return View(profesor);
    }

    // POST: Profesor/DeleteConfirmed/5
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var profesor = await _context.Profesor
            .Include(p => p.ProfesorMaterias)
            .FirstOrDefaultAsync(p => p.ID == id);

        if (profesor != null)
        {
            _context.Profesor.Remove(profesor);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }





    private bool ProfesorExists(int id)
    {
        return _context.Profesor.Any(e => e.ID == id);
    }
}
