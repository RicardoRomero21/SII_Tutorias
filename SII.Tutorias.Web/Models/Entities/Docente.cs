using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SII.Tutorias.Web.Models.Entities;

[Table("Docentes")]
public class Docente
{
    [Key]
    [StringLength(20)]
    public string DocenteId { get; set; } = null!;

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Required]
    [StringLength(100)]
    public string Apellido { get; set; } = null!;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string CorreoInstitucional { get; set; } = null!;

    public int MaxTutorados { get; set; } = 40;

    public bool Activo { get; set; } = true;

    public virtual ICollection<AsignacionTutoria> Asignaciones { get; set; } = new List<AsignacionTutoria>();
}