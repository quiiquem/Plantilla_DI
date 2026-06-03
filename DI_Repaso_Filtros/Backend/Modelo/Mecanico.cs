using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DI_Repaso_Filtros.Backend.Modelo;

[Table("mecanicos")]
public partial class Mecanico
{
    [Key]
    [Column("MecanicoID")]
    public int MecanicoId { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(50)]
    public string? Especialidad { get; set; }

    [Column(TypeName = "bit(1)")]
    public ulong? Activo { get; set; }

    [InverseProperty("Mecanico")]
    public virtual ICollection<Reparacione> Reparaciones { get; set; } = new List<Reparacione>();
}
