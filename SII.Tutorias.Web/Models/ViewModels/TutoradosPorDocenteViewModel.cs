namespace SII.Tutorias.Web.Models.ViewModels;

public class TutoradosPorDocenteViewModel
{
    public string? DocenteSeleccionadoId { get; set; }
    public List<DocenteResumenViewModel> Docentes { get; set; } = new();
}

public class DocenteResumenViewModel
{
    public string DocenteId { get; set; } = null!;
    public string NombreCompleto { get; set; } = null!;
    public string CorreoInstitucional { get; set; } = null!;
    public int MaxTutorados { get; set; }
    public int TotalTutorados => AlumnosAsignados.Count;
    public int CupoDisponible => Math.Max(0, MaxTutorados - TotalTutorados);
    public double PorcentajeOcupacion => MaxTutorados > 0 ? Math.Round((double)TotalTutorados / MaxTutorados * 100, 1) : 0;

    public List<AlumnoTutoradoViewModel> AlumnosAsignados { get; set; } = new();
}

public class AlumnoTutoradoViewModel
{
    public int AsignacionId { get; set; }
    public string EstudianteId { get; set; } = null!;
    public string NombreCompleto { get; set; } = null!;
    public string CarreraClave { get; set; } = null!;
    public int Semestre { get; set; }
    public string Grupo { get; set; } = null!;
    public string PeriodoLectivo { get; set; } = null!;
    public DateTime FechaAsignacion { get; set; }
    public bool FaltaEstudioSocioeconomico { get; set; }
    public bool EsVulnerable { get; set; }
}

