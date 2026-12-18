using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EvaluacionParcial2.Models;

public partial class Cita
{
    public int CitaId { get; set; }

    [Display(Name = "Paciente")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un paciente.")]
    public int PacienteId { get; set; }

    [Display(Name = "Doctor")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un doctor.")]
    public int DoctorId { get; set; }

    [Display(Name = "Fecha y hora")]
    [Required(ErrorMessage = "La fecha y hora de la cita son obligatorias.")]
    public DateTime FechaCita { get; set; }

    [Display(Name = "Motivo")]
    [StringLength(255, ErrorMessage = "El motivo no puede superar los 255 caracteres.")]
    public string? Motivo { get; set; }

    [Display(Name = "Estado")]
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [RegularExpression("^(Programada|Completada|Cancelada)$", ErrorMessage = "Seleccione un estado válido.")]
    public string? Estado { get; set; }

    public virtual Doctore Doctor { get; set; } = null!;

    public virtual Paciente Paciente { get; set; } = null!;
}
