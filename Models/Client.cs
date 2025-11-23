using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Models;

[Table("clients")]
public partial class Client
{
    [Key]
    [Column(TypeName = "int(11)")]
    public int Id { get; set; }

    [StringLength(100)]
    public string Nom { get; set; } = null!;

    [StringLength(100)]
    public string Prenom { get; set; } = null!;

    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? Telephone { get; set; }

    [InverseProperty("Client")]
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
