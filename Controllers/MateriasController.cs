using ColegioCrud.DBContext;
using ColegioCrud.Models;
using ColegioCrud.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace ColegioCrud.Controllers
{
    public class MateriasController : Controller
    {
        private readonly DBContextColegio _context;

        public MateriasController(DBContextColegio context)
        {
            _context = context;
        }

        // GET: Materias
        public async Task<IActionResult> Index()
        {
            var materias = await _context.Materias
                .Include(m => m.ProfesorMaterias)
                .ThenInclude(pm => pm.Profesor)
                .ToListAsync();
            return View(materias);
        }

        // GET: Materias/Create
        public IActionResult Create()
        {
            var viewModel = new MateriaViewModel
            {
                ProfesoresDisponibles = _context.Profesor.ToList()
            };
            return View(viewModel);
        }

        // POST: Materias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MateriaViewModel viewModel)
        {

            ModelState.Remove("ProfesoresDisponibles"); 
            if (ModelState.IsValid)
            {
                var materia = new Materia
                {
                    Nombre = viewModel.Nombre,
                    ProfesorMaterias = viewModel.ProfesorIds.Select(id => new ProfesorMateria
                    {
                        ProfesorID = id
                    }).ToList()
                };

                _context.Add(materia);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            viewModel.ProfesoresDisponibles = _context.Profesor.ToList();
            return View(viewModel);
        }

        // GET: Materias/Edit/5
        // GET: Materias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var materia = await _context.Materias
                .Include(m => m.ProfesorMaterias)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (materia == null)
            {
                return NotFound();
            }

            var viewModel = new MateriaViewModel
            {
                ID = materia.ID,
                Nombre = materia.Nombre,
                ProfesorIds = materia.ProfesorMaterias.Select(pm => pm.ProfesorID).ToList(),
                ProfesoresDisponibles = _context.Profesor.ToList()
            };

            return View(viewModel);
        }

        // POST: Materias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MateriaViewModel viewModel)
        {
            if (id != viewModel.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var materia = await _context.Materias
                        .Include(m => m.ProfesorMaterias)
                        .FirstOrDefaultAsync(m => m.ID == id);

                    if (materia == null)
                    {
                        return NotFound();
                    }

                    materia.Nombre = viewModel.Nombre;
                    materia.ProfesorMaterias = viewModel.ProfesorIds.Select(profesorId => new ProfesorMateria
                    {
                        ProfesorID = profesorId,
                        MateriaID = materia.ID
                    }).ToList();

                    _context.Update(materia);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MateriaExists(viewModel.ID))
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
            viewModel.ProfesoresDisponibles = _context.Profesor.ToList();
            return View(viewModel);
        }


        // GET: Materias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var materia = await _context.Materias
                .Include(m => m.ProfesorMaterias)
                .ThenInclude(pm => pm.Profesor)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (materia == null)
            {
                return NotFound();
            }

            return View(materia);
        }

        // POST: Materias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var materia = await _context.Materias.FindAsync(id);
            _context.Materias.Remove(materia);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MateriaExists(int id)
        {
            return _context.Materias.Any(e => e.ID == id);
        }
    }
}
