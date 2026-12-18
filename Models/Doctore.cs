using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EvaluacionParcial2.Models;

public partial class Doctore
{
    public int DoctorId { get; set; }

    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ][A-Za-zÀ-ÖØ-öø-ÿ\s'-]*$", ErrorMessage = "El nombre solo puede contener letras, espacios, apóstrofes y guiones.")]
    public string Nombre { get; set; } = null!;

    [Display(Name = "Apellido")]
    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El apellido debe tener entre 2 y 100 caracteres.")]
    [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ][A-Za-zÀ-ÖØ-öø-ÿ\s'-]*$", ErrorMessage = "El apellido solo puede contener letras, espacios, apóstrofes y guiones.")]
    public string Apellido { get; set; } = null!;

    [Display(Name = "Especialidad")]
    [Required(ErrorMessage = "La especialidad es obligatoria.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "La especialidad debe tener entre 2 y 100 caracteres.")]
    public string Especialidad { get; set; } = null!;

    [Display(Name = "Teléfono")]
    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(20, MinimumLength = 7, ErrorMessage = "El teléfono debe tener entre 7 y 20 caracteres.")]
    [RegularExpression(@"^(?=.*\d)[0-9+() -]{7,20}$", ErrorMessage = "Ingrese un teléfono válido.")]
    public string Telefono { get; set; } = null!;

    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();
}
