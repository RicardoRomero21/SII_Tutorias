using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SII.Tutorias.Web.Models;
using SII.Tutorias.Web.Models.Entities;
using SII.Tutorias.Web.Models.ViewModels;

namespace SII.Tutorias.Web.Controllers;

public class AsignacionTutoresController : Controller
{
    private readonly TutoriasDbContext _context;

    public AsignacionTutoresController(TutoriasDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? carrera, int? semestre, string? grupo)
    {
        var viewModel = await ConstruirIndexViewModelAsync(carrera, semestre, grupo);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Asignar(AsignacionIndexViewModel model)
    {
        var form = model.FormularioAsignacion;

        if (form.EstudiantesSeleccionados == null || !form.EstudiantesSeleccionados.Any())
        {
            TempData["Error"] = "Debe marcar al menos un estudiante de la lista para proceder con la asignación.";
            return RedirectToAction(nameof(Index), new { carrera = model.CarreraSeleccionada, semestre = model.SemestreSeleccionado, grupo = model.GrupoSeleccionado });
        }

        using var transaccion = await _context.Database.BeginTransactionAsync();
        try
        {
            var docente = await _context.Docentes
                .Include(d => d.Asignaciones)
                .FirstOrDefaultAsync(d => d.DocenteId == form.DocenteId && d.Activo);

            if (docente == null)
            {
                TempData["Error"] = "El tutor seleccionado no existe o no se encuentra activo.";
                return RedirectToAction(nameof(Index));
            }

            int tutoradosActuales = docente.Asignaciones.Count(a => a.Estatus == EstatusAsignacion.Activo);
            int nuevosSolicitados = form.EstudiantesSeleccionados.Count;

            // Validación estricta del tope de 40 tutorados por docente
            if (tutoradosActuales + nuevosSolicitados > docente.MaxTutorados)
            {
                int cupoRestante = Math.Max(0, docente.MaxTutorados - tutoradosActuales);
                TempData["Error"] = $"Tope excedido: El profesor {docente.Nombre} {docente.Apellido} cuenta con {tutoradosActuales} alumnos y solo tiene cupo para {cupoRestante} más (Tope máximo: {docente.MaxTutorados}).";
                return RedirectToAction(nameof(Index), new { carrera = model.CarreraSeleccionada, semestre = model.SemestreSeleccionado, grupo = model.GrupoSeleccionado });
            }

            var nuevasAsignaciones = form.EstudiantesSeleccionados.Select(estId => new AsignacionTutoria
            {
                EstudianteId = estId,
                DocenteId = form.DocenteId,
                PeriodoLectivo = form.PeriodoLectivo,
                FechaAsignacion = DateTime.UtcNow,
                Estatus = EstatusAsignacion.Activo
            }).ToList();

            await _context.AsignacionesTutoria.AddRangeAsync(nuevasAsignaciones);
            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            TempData["Exito"] = $"Asignación exitosa: Se asignaron {nuevasAsignaciones.Count} alumno(s) a {docente.Nombre} {docente.Apellido}.";
        }
        catch (Exception)
        {
            await transaccion.RollbackAsync();
            TempData["Error"] = "Ocurrió un error inesperado al procesar la asignación.";
        }

        return RedirectToAction(nameof(Index), new { carrera = model.CarreraSeleccionada, semestre = model.SemestreSeleccionado, grupo = model.GrupoSeleccionado });
    }

    [HttpGet]
    public async Task<IActionResult> TutoradosPorDocente(string? docenteId)
    {
        var docentes = await _context.Docentes
            .AsNoTracking()
            .Where(d => d.Activo)
            .OrderBy(d => d.Nombre)
            .ThenBy(d => d.Apellido)
            .Select(d => new DocenteResumenViewModel
            {
                DocenteId = d.DocenteId,
                NombreCompleto = d.Nombre + " " + d.Apellido,
                CorreoInstitucional = d.CorreoInstitucional,
                MaxTutorados = d.MaxTutorados,
                AlumnosAsignados = d.Asignaciones
                    .Where(a => a.Estatus == EstatusAsignacion.Activo)
                    .OrderBy(a => a.Estudiante.Semestre)
                    .ThenBy(a => a.Estudiante.Apellido)
                    .Select(a => new AlumnoTutoradoViewModel
                    {
                        AsignacionId = a.AsignacionId,
                        EstudianteId = a.EstudianteId,
                        NombreCompleto = a.Estudiante.Nombre + " " + a.Estudiante.Apellido,
                        CarreraClave = a.Estudiante.CarreraClave,
                        Semestre = a.Estudiante.Semestre,
                        Grupo = a.Estudiante.Grupo,
                        PeriodoLectivo = a.PeriodoLectivo,
                        FechaAsignacion = a.FechaAsignacion,
                        FaltaEstudioSocioeconomico = !a.Estudiante.EstudioSocioeconomicoCompleto,
                        EsVulnerable = a.Estudiante.Vulnerabilidad
                    })
                    .ToList()
            })
            .ToListAsync();

        var viewModel = new TutoradosPorDocenteViewModel
        {
            DocenteSeleccionadoId = docenteId ?? docentes.FirstOrDefault()?.DocenteId,
            Docentes = docentes
        };

        return View(viewModel);
    }

    private async Task<AsignacionIndexViewModel> ConstruirIndexViewModelAsync(string? carrera, int? semestre, string? grupo)
    {
        var queryPendientes = _context.Estudiantes
            .AsNoTracking()
            .Where(e => !_context.AsignacionesTutoria.Any(a => a.EstudianteId == e.EstudianteId && a.Estatus == EstatusAsignacion.Activo));

        int totalSinTutor = await queryPendientes.CountAsync();
        int primerSemestreSinTutor = await queryPendientes.CountAsync(e => e.Semestre == 1);

        if (!string.IsNullOrWhiteSpace(carrera))
            queryPendientes = queryPendientes.Where(e => e.CarreraClave == carrera);

        if (semestre.HasValue)
            queryPendientes = queryPendientes.Where(e => e.Semestre == semestre.Value);

        if (!string.IsNullOrWhiteSpace(grupo))
            queryPendientes = queryPendientes.Where(e => e.Grupo == grupo);

        // Prioridad: 1.er semestre y luego orden alfabético
        var listaEstudiantes = await queryPendientes
            .OrderBy(e => e.Semestre == 1 ? 0 : 1)
            .ThenBy(e => e.Apellido)
            .Select(e => new EstudianteItemViewModel
            {
                EstudianteId = e.EstudianteId,
                NombreCompleto = e.Nombre + " " + e.Apellido,
                CarreraClave = e.CarreraClave,
                Semestre = e.Semestre,
                Grupo = e.Grupo,
                FaltaEstudioSocioeconomico = !e.EstudioSocioeconomicoCompleto,
                EsVulnerable = e.Vulnerabilidad
            })
            .ToListAsync();

        var carreras = await _context.Estudiantes
            .Select(e => e.CarreraClave)
            .Distinct()
            .OrderBy(c => c)
            .Select(c => new SelectListItem { Value = c, Text = c, Selected = (c == carrera) })
            .ToListAsync();

        var docentes = await _context.Docentes
            .AsNoTracking()
            .Where(d => d.Activo)
            .OrderBy(d => d.Nombre)
            .ThenBy(d => d.Apellido)
            .Select(d => new
            {
                d.DocenteId,
                NombreCompleto = d.Nombre + " " + d.Apellido,
                Tutorados = d.Asignaciones.Count(a => a.Estatus == EstatusAsignacion.Activo),
                d.MaxTutorados
            })
            .ToListAsync();

        var docentesListItems = docentes.Select(d => new SelectListItem
        {
            Value = d.DocenteId,
            Text = $"{d.NombreCompleto} ({d.Tutorados}/{d.MaxTutorados} alumnos)" + (d.Tutorados >= d.MaxTutorados ? " - [LLENO]" : ""),
            Disabled = d.Tutorados >= d.MaxTutorados
        }).ToList();

        return new AsignacionIndexViewModel
        {
            CarreraSeleccionada = carrera,
            SemestreSeleccionado = semestre,
            GrupoSeleccionado = grupo,
            Carreras = carreras,
            DocentesDisponibles = docentesListItems,
            TotalAlumnosSinTutor = totalSinTutor,
            AlumnosPrimerSemestreSinTutor = primerSemestreSinTutor,
            Estudiantes = listaEstudiantes
        };
    }
}