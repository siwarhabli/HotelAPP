using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Models;

[Table("chambres")]
public partial class Chambre
{
    [Key]
    [Column(TypeName = "int(11)")]
    public int Id { get; set; }

    [StringLength(10)]
    public string Numero { get; set; } = null!;

    [StringLength(50)]
    public string? Type { get; set; }

    [Precision(10, 2)]
    public decimal Prix { get; set; }

    public bool Disponible { get; set; }  // Non-nullable


    [InverseProperty("Chambre")]
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
