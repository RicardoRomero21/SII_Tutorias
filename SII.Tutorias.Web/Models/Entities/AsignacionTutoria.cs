using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SII.Tutorias.Web.Models.Entities;

public enum EstatusAsignacion { Activo, Inactivo, Reasignado }

[Table("AsignacionesTutoria")]
public class AsignacionTutoria
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int AsignacionId { get; set; }

    [Required]
    [StringLength(20)]
    public string EstudianteId { get; set; } = null!;

    [Required]
    [StringLength(20)]
    public string DocenteId { get; set; } = null!;

    [Required]
    [StringLength(10)]
    public string PeriodoLectivo { get; set; } = null!;

    public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;

    public EstatusAsignacion Estatus { get; set; } = EstatusAsignacion.Activo;

    [ForeignKey(nameof(EstudianteId))]
    public virtual Estudiante Estudiante { get; set; } = null!;

    [ForeignKey(nameof(DocenteId))]
    public virtual Docente Docente { get; set; } = null!;
}