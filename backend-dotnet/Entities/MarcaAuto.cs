using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_dotnet.Entities;

/// <summary>
/// Entidad que representa una marca de autos.
/// </summary>
[Table("MarcasAutos")]
public class MarcaAuto
{
    /// <summary>
    /// Identificador único de la marca.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Nombre de la marca de autos.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;
}