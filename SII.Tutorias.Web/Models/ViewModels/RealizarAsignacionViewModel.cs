using System.ComponentModel.DataAnnotations;

namespace SII.Tutorias.Web.Models.ViewModels;

public class RealizarAsignacionViewModel
{
    [Required(ErrorMessage = "Debe seleccionar un tutor docente.")]
    public string DocenteId { get; set; } = null!;

    [Required]
    public string PeriodoLectivo { get; set; } = "2024-2";

    [Required]
    public List<string> EstudiantesSeleccionados { get; set; } = new();
}