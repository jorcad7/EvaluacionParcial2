using System;
using System.Collections.Generic;

namespace EvaluacionParcial2.Models;

public partial class Cita
{
    public int CitaId { get; set; }

    public int PacienteId { get; set; }

    public int DoctorId { get; set; }

    public DateTime FechaCita { get; set; }

    public string? Motivo { get; set; }

    public string? Estado { get; set; }

    public virtual Doctore Doctor { get; set; } = null!;

    public virtual Paciente Paciente { get; set; } = null!;
}
