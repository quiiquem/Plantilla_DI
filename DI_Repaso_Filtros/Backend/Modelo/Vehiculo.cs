using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DI_Repaso_Filtros.Backend.Modelo;

[Table("vehiculos")]
[Index("ClienteId", Name = "ClienteID")]
[Index("Matricula", Name = "Matricula", IsUnique = true)]
public partial class Vehiculo
{
    [Key]
    [Column("VehiculoID")]
    public int VehiculoId { get; set; }

    [StringLength(15)]
    public string Matricula { get; set; } = null!;

    [StringLength(50)]
    public string Marca { get; set; } = null!;

    [StringLength(50)]
    public string Modelo { get; set; } = null!;

    public int Año { get; set; }

    [Column("ClienteID")]
    public int ClienteId { get; set; }

    [ForeignKey("ClienteId")]
    [InverseProperty("Vehiculos")]
    public virtual Cliente Cliente { get; set; } = null!;

    [InverseProperty("Vehiculo")]
    public virtual ICollection<Reparacione> Reparaciones { get; set; } = new List<Reparacione>();
}
