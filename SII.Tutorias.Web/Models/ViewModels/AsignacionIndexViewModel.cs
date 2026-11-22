using Microsoft.AspNetCore.Mvc.Rendering;

namespace SII.Tutorias.Web.Models.ViewModels;

public class AsignacionIndexViewModel
{
    public string? CarreraSeleccionada { get; set; }
    public int? SemestreSeleccionado { get; set; }
    public string? GrupoSeleccionado { get; set; }

    public List<SelectListItem> Carreras { get; set; } = new();
    public List<SelectListItem> DocentesDisponibles { get; set; } = new();

    public int TotalAlumnosSinTutor { get; set; }
    public int AlumnosPrimerSemestreSinTutor { get; set; }

    public List<EstudianteItemViewModel> Estudiantes { get; set; } = new();

    public RealizarAsignacionViewModel FormularioAsignacion { get; set; } = new();
}

public class EstudianteItemViewModel
{
    public string EstudianteId { get; set; } = null!;
    public string NombreCompleto { get; set; } = null!;
    public string CarreraClave { get; set; } = null!;
    public int Semestre { get; set; }
    public string Grupo { get; set; } = null!;
    public bool FaltaEstudioSocioeconomico { get; set; }
    public bool EsVulnerable { get; set; }
}