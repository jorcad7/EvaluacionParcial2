using System;
using System.Collections.Generic;

namespace EvaluacionParcial2.Models;

public partial class Doctore
{
    public int DoctorId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Especialidad { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();
}
