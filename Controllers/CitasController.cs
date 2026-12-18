using EvaluacionParcial2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EvaluacionParcial2.Controllers;

public class CitasController : Controller
{
    private readonly HospitalDbContext _context;

    public CitasController(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var citas = await _context.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Doctor)
            .OrderBy(c => c.FechaCita)
            .ToListAsync();
        return View(citas);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _context.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Doctor)
            .FirstOrDefaultAsync(c => c.CitaId == id);
        return cita == null ? NotFound() : View(cita);
    }

    public async Task<IActionResult> Create()
    {
        await CargarListasAsync();
        return View(new Cita { Estado = "Programada", FechaCita = DateTime.Now.AddHours(1) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PacienteId,DoctorId,FechaCita,Motivo,Estado")] Cita cita)
    {
        await ValidarCitaAsync(cita);
        if (!ModelState.IsValid)
        {
            await CargarListasAsync(cita.PacienteId, cita.DoctorId);
            return View(cita);
        }

        _context.Citas.Add(cita);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _context.Citas.FindAsync(id);
        if (cita == null)
        {
            return NotFound();
        }

        await CargarListasAsync(cita.PacienteId, cita.DoctorId);
        return View(cita);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("CitaId,PacienteId,DoctorId,FechaCita,Motivo,Estado")] Cita cita)
    {
        if (id != cita.CitaId)
        {
            return NotFound();
        }

        await ValidarCitaAsync(cita, id);
        if (!ModelState.IsValid)
        {
            await CargarListasAsync(cita.PacienteId, cita.DoctorId);
            return View(cita);
        }

        var existente = await _context.Citas.FindAsync(id);
        if (existente == null)
        {
            return NotFound();
        }

        existente.PacienteId = cita.PacienteId;
        existente.DoctorId = cita.DoctorId;
        existente.FechaCita = cita.FechaCita;
        existente.Motivo = cita.Motivo;
        existente.Estado = cita.Estado;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _context.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Doctor)
            .FirstOrDefaultAsync(c => c.CitaId == id);
        return cita == null ? NotFound() : View(cita);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cita = await _context.Citas.FindAsync(id);
        if (cita == null)
        {
            return NotFound();
        }

        _context.Citas.Remove(cita);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidarCitaAsync(Cita cita, int? citaIdExcluir = null)
    {
        if (cita.FechaCita == default)
        {
            ModelState.AddModelError(nameof(cita.FechaCita), "La fecha y hora de la cita son obligatorias.");
        }

        if (!await _context.Pacientes.AnyAsync(p => p.PacienteId == cita.PacienteId))
        {
            ModelState.AddModelError(nameof(cita.PacienteId), "Seleccione un paciente registrado.");
        }

        if (!await _context.Doctores.AnyAsync(d => d.DoctorId == cita.DoctorId))
        {
            ModelState.AddModelError(nameof(cita.DoctorId), "Seleccione un doctor registrado.");
        }

        if (cita.FechaCita != default &&
            await _context.Citas.AnyAsync(c =>
                c.CitaId != citaIdExcluir &&
                c.Estado == "Programada" &&
                c.DoctorId == cita.DoctorId &&
                c.FechaCita == cita.FechaCita))
        {
            ModelState.AddModelError(nameof(cita.FechaCita), "El doctor ya tiene una cita programada a esa hora.");
        }
    }

    private async Task CargarListasAsync(int? pacienteSeleccionado = null, int? doctorSeleccionado = null)
    {
        var pacientes = await _context.Pacientes
            .OrderBy(p => p.Apellido)
            .ThenBy(p => p.Nombre)
            .Select(p => new { p.PacienteId, NombreCompleto = p.Nombre + " " + p.Apellido })
            .ToListAsync();
        var doctores = await _context.Doctores
            .OrderBy(d => d.Apellido)
            .ThenBy(d => d.Nombre)
            .Select(d => new { d.DoctorId, NombreCompleto = d.Nombre + " " + d.Apellido + " - " + d.Especialidad })
            .ToListAsync();

        ViewBag.Pacientes = new SelectList(pacientes, "PacienteId", "NombreCompleto", pacienteSeleccionado);
        ViewBag.Doctores = new SelectList(doctores, "DoctorId", "NombreCompleto", doctorSeleccionado);
    }
}
