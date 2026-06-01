using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.Models;

public partial class Citum
{
    [Key]
    public int IdCita { get; set; }

    public DateTime? FechaHora { get; set; }

    public string? Motivo { get; set; }

    public string? Estado { get; set; }

    public int? Mascota { get; set; }

    public int? Veterinario { get; set; }

    public virtual ICollection<DetalleHistoriaClinica> DetalleHistoriaClinicas { get; set; } = new List<DetalleHistoriaClinica>();

    public virtual Mascotum? MascotaNavigation { get; set; }

    public virtual Persona? VeterinarioNavigation { get; set; }
}