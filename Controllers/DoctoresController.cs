using EvaluacionParcial2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EvaluacionParcial2.Controllers;

public class DoctoresController : Controller
{
    private readonly HospitalDbContext _context;

    public DoctoresController(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Doctores.OrderBy(d => d.Apellido).ThenBy(d => d.Nombre).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var doctor = await _context.Doctores.FirstOrDefaultAsync(d => d.DoctorId == id);
        return doctor == null ? NotFound() : View(doctor);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Apellido,Especialidad,Telefono")] Doctore doctor)
    {
        if (!ModelState.IsValid)
        {
            return View(doctor);
        }

        _context.Doctores.Add(doctor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var doctor = await _context.Doctores.FindAsync(id);
        return doctor == null ? NotFound() : View(doctor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("DoctorId,Nombre,Apellido,Especialidad,Telefono")] Doctore doctor)
    {
        if (id != doctor.DoctorId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(doctor);
        }

        var existente = await _context.Doctores.FindAsync(id);
        if (existente == null)
        {
            return NotFound();
        }

        existente.Nombre = doctor.Nombre;
        existente.Apellido = doctor.Apellido;
        existente.Especialidad = doctor.Especialidad;
        existente.Telefono = doctor.Telefono;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var doctor = await _context.Doctores.FirstOrDefaultAsync(d => d.DoctorId == id);
        return doctor == null ? NotFound() : View(doctor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var doctor = await _context.Doctores.FindAsync(id);
        if (doctor == null)
        {
            return NotFound();
        }

        if (await _context.Citas.AnyAsync(c => c.DoctorId == id))
        {
            ModelState.AddModelError(string.Empty, "No se puede eliminar el doctor porque tiene citas registradas.");
            return View("Delete", doctor);
        }

        _context.Doctores.Remove(doctor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
