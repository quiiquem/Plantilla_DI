using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DI_Repaso_Filtros.Backend.Modelo;

[Table("reparaciones")]
[Index("MecanicoId", Name = "MecanicoID")]
[Index("VehiculoId", Name = "VehiculoID")]
public partial class Reparacione
{
    [Key]
    [Column("ReparacionID")]
    public int ReparacionId { get; set; }

    [Column("VehiculoID")]
    public int VehiculoId { get; set; }

    [Column("MecanicoID")]
    public int MecanicoId { get; set; }

    [Column(TypeName = "text")]
    public string Descripcion { get; set; } = null!;

    [Precision(10)]
    public decimal Coste { get; set; }

    [Column(TypeName = "date")]
    public DateTime? FechaEntrada { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FechaSalida { get; set; }

    [StringLength(20)]
    public string? Estado { get; set; }

    [ForeignKey("MecanicoId")]
    [InverseProperty("Reparaciones")]
    public virtual Mecanico Mecanico { get; set; } = null!;

    [ForeignKey("VehiculoId")]
    [InverseProperty("Reparaciones")]
    public virtual Vehiculo Vehiculo { get; set; } = null!;
}
