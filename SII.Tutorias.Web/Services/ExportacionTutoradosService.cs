using System.Globalization;
using System.Text;
using SII.Tutorias.Web.Models.ViewModels;

namespace SII.Tutorias.Web.Services;

public sealed record ArchivoExportado(byte[] Contenido, string ContentType, string NombreArchivo);

public interface IExportacionTutoradosService
{
    ArchivoExportado GenerarCsvTutorados(DocenteResumenViewModel docente, DateTime fechaEmisionUtc);
}

public class ExportacionTutoradosService : IExportacionTutoradosService
{
    private const string CsvContentType = "text/csv; charset=utf-8";
    private static readonly char[] CaracteresFormulaPeligrosos = ['=', '+', '-', '@', '\t', '\r'];

    public ArchivoExportado GenerarCsvTutorados(DocenteResumenViewModel docente, DateTime fechaEmisionUtc)
    {
        ArgumentNullException.ThrowIfNull(docente);

        var sb = new StringBuilder();
        var fechaLocal = fechaEmisionUtc.ToLocalTime();

        // Encabezado institucional y resumen del docente
        AgregarFila(sb, "Sistema Integral de Información (SII) - Lista de Alumnos Tutorados");
        AgregarFila(sb, "Docente", docente.NombreCompleto);
        AgregarFila(sb, "Clave", docente.DocenteId);
        AgregarFila(sb, "Correo Institucional", docente.CorreoInstitucional);
        AgregarFila(sb, "Tutorados Activos", $"{docente.TotalTutorados} de {docente.MaxTutorados}");
        AgregarFila(sb, "Cupo Disponible", docente.CupoDisponible.ToString(CultureInfo.InvariantCulture));
        AgregarFila(sb, "Fecha de Emisión", fechaLocal.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));
        sb.Append("\r\n");

        // Encabezados de la tabla de tutorados
        AgregarFila(
            sb,
            "Matrícula",
            "Estudiante",
            "Carrera",
            "Semestre",
            "Grupo",
            "Periodo Lectivo",
            "Fecha de Asignación",
            "Estudio Socioeconómico",
            "Vulnerabilidad",
            "Resumen de Alertas");

        foreach (var alumno in docente.AlumnosAsignados)
        {
            string estudio = alumno.FaltaEstudioSocioeconomico ? "Pendiente" : "Completo";
            string vulnerabilidad = alumno.EsVulnerable ? "Sí" : "No";
            string resumenAlertas = ConstruirResumenAlertas(alumno.FaltaEstudioSocioeconomico, alumno.EsVulnerable);

            AgregarFila(
                sb,
                alumno.EstudianteId,
                alumno.NombreCompleto,
                alumno.CarreraClave,
                alumno.Semestre.ToString(CultureInfo.InvariantCulture),
                alumno.Grupo,
                alumno.PeriodoLectivo,
                alumno.FechaAsignacion.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                estudio,
                vulnerabilidad,
                resumenAlertas);
        }

        // UTF-8 con BOM explícito para compatibilidad inmediata con Microsoft Excel
        var utf8Bom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        byte[] bom = utf8Bom.GetPreamble();
        byte[] cuerpo = utf8Bom.GetBytes(sb.ToString());
        byte[] contenidoFinal = new byte[bom.Length + cuerpo.Length];
        Buffer.BlockCopy(bom, 0, contenidoFinal, 0, bom.Length);
        Buffer.BlockCopy(cuerpo, 0, contenidoFinal, bom.Length, cuerpo.Length);

        string nombreArchivo = ConstruirNombreArchivoSeguro(docente.DocenteId, docente.NombreCompleto);
        return new ArchivoExportado(contenidoFinal, CsvContentType, nombreArchivo);
    }

    private static string ConstruirResumenAlertas(bool faltaEstudio, bool esVulnerable)
    {
        if (faltaEstudio && esVulnerable) return "Falta Estudio / Vulnerable";
        if (faltaEstudio) return "Falta Estudio";
        if (esVulnerable) return "Vulnerable";
        return "Al corriente";
    }

    private static void AgregarFila(StringBuilder sb, params string[] valores)
    {
        for (int i = 0; i < valores.Length; i++)
        {
            if (i > 0) sb.Append(',');
            sb.Append(EscaparCampoCsv(valores[i]));
        }
        sb.Append("\r\n");
    }

    private static string EscaparCampoCsv(string? valor)
    {
        string texto = valor ?? string.Empty;

        // Protección contra inyección de fórmulas en hojas de cálculo (CSV Injection)
        string sinEspaciosInicio = texto.TrimStart();
        bool riesgoFormula = sinEspaciosInicio.Length > 0 && CaracteresFormulaPeligrosos.Contains(sinEspaciosInicio[0]);
        if (riesgoFormula)
        {
            texto = "'" + texto;
        }

        bool requiereComillas = riesgoFormula || texto.IndexOfAny([',', '"', '\r', '\n']) >= 0;
        if (!requiereComillas)
        {
            return texto;
        }

        return "\"" + texto.Replace("\"", "\"\"") + "\"";
    }

    private static string ConstruirNombreArchivoSeguro(string docenteId, string nombreCompleto)
    {
        string idLimpio = SanitizarSegmentoArchivo(docenteId);
        string nombreLimpio = SanitizarSegmentoArchivo(nombreCompleto);

        if (string.IsNullOrEmpty(idLimpio)) idLimpio = "Docente";
        return string.IsNullOrEmpty(nombreLimpio)
            ? $"Lista_Tutorados_{idLimpio}.csv"
            : $"Lista_Tutorados_{idLimpio}_{nombreLimpio}.csv";
    }

    private static string SanitizarSegmentoArchivo(string? entrada)
    {
        if (string.IsNullOrWhiteSpace(entrada)) return string.Empty;

        string normalizado = entrada.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalizado.Length);
        bool ultimoFueGuionBajo = false;

        foreach (char c in normalizado)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsAsciiLetterOrDigit(c) || c == '-')
            {
                sb.Append(c);
                ultimoFueGuionBajo = false;
            }
            else if ((char.IsWhiteSpace(c) || c == '_') && !ultimoFueGuionBajo && sb.Length > 0)
            {
                sb.Append('_');
                ultimoFueGuionBajo = true;
            }
        }

        return sb.ToString().Trim('_');
    }
}
