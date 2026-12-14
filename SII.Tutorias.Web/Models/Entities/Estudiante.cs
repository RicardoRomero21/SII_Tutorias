using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SII.Tutorias.Web.Models.Entities;

public enum GeneroEstudiante { Hombre, Mujer }

[Table("Estudiantes")]
public class Estudiante
{
    [Key]
    [StringLength(20)]
    public string EstudianteId { get; set; } = null!;

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Required]
    [StringLength(100)]
    public string Apellido { get; set; } = null!;

    [Required]
    [StringLength(10)]
    public string CarreraClave { get; set; } = null!;

    [Range(1, 12)]
    public int Semestre { get; set; }

    [Required]
    [StringLength(10)]
    public string Grupo { get; set; } = null!;

    [Required]
    public GeneroEstudiante Genero { get; set; } = GeneroEstudiante.Hombre;

    public bool EstudioSocioeconomicoCompleto { get; set; } = false;

    public bool Vulnerabilidad { get; set; } = false;

    public virtual AsignacionTutoria? Asignacion { get; set; }
}