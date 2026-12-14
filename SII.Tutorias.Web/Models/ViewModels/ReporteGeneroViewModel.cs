namespace SII.Tutorias.Web.Models.ViewModels;

public class ReporteGeneroViewModel
{
    public DateTime FechaGeneracion { get; set; } = DateTime.Now;
    public List<CarreraGeneroResumenViewModel> Carreras { get; set; } = new();

    // Totales globales Bloque 1 (1.er Semestre / Nuevo Ingreso)
    public int TotalPrimerSemestreHombres => Carreras.Sum(c => c.PrimerSemestreHombres);
    public int TotalPrimerSemestreMujeres => Carreras.Sum(c => c.PrimerSemestreMujeres);
    public int TotalPrimerSemestre => TotalPrimerSemestreHombres + TotalPrimerSemestreMujeres;

    // Totales globales Bloque 2 (2.° Semestre en adelante)
    public int TotalSegundoEnAdelanteHombres => Carreras.Sum(c => c.SegundoEnAdelanteHombres);
    public int TotalSegundoEnAdelanteMujeres => Carreras.Sum(c => c.SegundoEnAdelanteMujeres);
    public int TotalSegundoEnAdelante => TotalSegundoEnAdelanteHombres + TotalSegundoEnAdelanteMujeres;

    // Gran Total Institucional
    public int GranTotalHombres => TotalPrimerSemestreHombres + TotalSegundoEnAdelanteHombres;
    public int GranTotalMujeres => TotalPrimerSemestreMujeres + TotalSegundoEnAdelanteMujeres;
    public int GranTotalInstitucional => GranTotalHombres + GranTotalMujeres;

    public double PorcentajeHombres => GranTotalInstitucional > 0
        ? Math.Round((double)GranTotalHombres / GranTotalInstitucional * 100, 1)
        : 0;

    public double PorcentajeMujeres => GranTotalInstitucional > 0
        ? Math.Round((double)GranTotalMujeres / GranTotalInstitucional * 100, 1)
        : 0;
}

public class CarreraGeneroResumenViewModel
{
    public string CarreraClave { get; set; } = null!;

    // Bloque 1: Primer Semestre (Nuevo Ingreso)
    public int PrimerSemestreHombres { get; set; }
    public int PrimerSemestreMujeres { get; set; }
    public int SubtotalPrimerSemestre => PrimerSemestreHombres + PrimerSemestreMujeres;

    // Bloque 2: Segundo Semestre en adelante
    public int SegundoEnAdelanteHombres { get; set; }
    public int SegundoEnAdelanteMujeres { get; set; }
    public int SubtotalSegundoEnAdelante => SegundoEnAdelanteHombres + SegundoEnAdelanteMujeres;

    // Totales por Carrera
    public int TotalHombres => PrimerSemestreHombres + SegundoEnAdelanteHombres;
    public int TotalMujeres => PrimerSemestreMujeres + SegundoEnAdelanteMujeres;
    public int TotalCarrera => TotalHombres + TotalMujeres;
}
