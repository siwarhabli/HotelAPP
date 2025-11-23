using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Models;

[Table("reservations")]
[Index("ChambreId", Name = "ChambreId")]
[Index("ClientId", Name = "ClientId")]
public partial class Reservation
{
    [Key]
    [Column(TypeName = "int(11)")]
    public int Id { get; set; }

    [Column(TypeName = "int(11)")]
    public int? ClientId { get; set; }

    [Column(TypeName = "int(11)")]
    public int? ChambreId { get; set; }

    public DateOnly? DateDebut { get; set; }

    public DateOnly? DateFin { get; set; }

    [ForeignKey("ChambreId")]
    [InverseProperty("Reservations")]
    public virtual Chambre? Chambre { get; set; }

    [ForeignKey("ClientId")]
    [InverseProperty("Reservations")]
    public virtual Client? Client { get; set; }
}
