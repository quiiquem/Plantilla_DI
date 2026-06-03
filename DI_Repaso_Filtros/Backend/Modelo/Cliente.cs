using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DI_Repaso_Filtros.Backend.Modelo;

[Table("clientes")]
[Index("Email", Name = "Email", IsUnique = true)]
public partial class Cliente
{
    [Key]
    [Column("ClienteID")]
    public int ClienteId { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(100)]
    public string Apellidos { get; set; } = null!;

    [StringLength(20)]
    public string? Telefono { get; set; }

    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime? FechaRegistro { get; set; }

    [InverseProperty("Cliente")]
    public virtual ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
}
