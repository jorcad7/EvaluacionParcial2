using EvaluacionParcial2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EvaluacionParcial2.Controllers;

public class PacientesController : Controller
{
    private readonly HospitalDbContext _context;

    public PacientesController(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Pacientes.OrderBy(p => p.Apellido).ThenBy(p => p.Nombre).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.PacienteId == id);
        return paciente == null ? NotFound() : View(paciente);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Apellido,FechaNacimiento,Telefono")] Paciente paciente)
    {
        if (paciente.FechaNacimiento == default)
        {
            ModelState.AddModelError(nameof(paciente.FechaNacimiento), "La fecha de nacimiento es obligatoria.");
        }
        else if (paciente.FechaNacimiento.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(paciente.FechaNacimiento), "La fecha de nacimiento no puede ser futura.");
        }

        if (!ModelState.IsValid)
        {
            return View(paciente);
        }

        _context.Pacientes.Add(paciente);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paciente = await _context.Pacientes.FindAsync(id);
        return paciente == null ? NotFound() : View(paciente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("PacienteId,Nombre,Apellido,FechaNacimiento,Telefono")] Paciente paciente)
    {
        if (id != paciente.PacienteId)
        {
            return NotFound();
        }

        if (paciente.FechaNacimiento == default)
        {
            ModelState.AddModelError(nameof(paciente.FechaNacimiento), "La fecha de nacimiento es obligatoria.");
        }
        else if (paciente.FechaNacimiento.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(paciente.FechaNacimiento), "La fecha de nacimiento no puede ser futura.");
        }

        if (!ModelState.IsValid)
        {
            return View(paciente);
        }

        var existente = await _context.Pacientes.FindAsync(id);
        if (existente == null)
        {
            return NotFound();
        }

        existente.Nombre = paciente.Nombre;
        existente.Apellido = paciente.Apellido;
        existente.FechaNacimiento = paciente.FechaNacimiento;
        existente.Telefono = paciente.Telefono;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.PacienteId == id);
        return paciente == null ? NotFound() : View(paciente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente == null)
        {
            return NotFound();
        }

        if (await _context.Citas.AnyAsync(c => c.PacienteId == id))
        {
            ModelState.AddModelError(string.Empty, "No se puede eliminar el paciente porque tiene citas registradas.");
            return View("Delete", paciente);
        }

        _context.Pacientes.Remove(paciente);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
