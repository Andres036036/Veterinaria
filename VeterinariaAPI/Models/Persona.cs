using System;
using System.Collections.Generic;

namespace VeterinariaAPI.Models;

public partial class Persona
{
    public int DocPersona { get; set; }

    public string? TipoDoc { get; set; }

    public string? Nombres { get; set; }

    public string? Apellidos { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public string? Usuario { get; set; }

    public string? Password { get; set; }

    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();

    public virtual ICollection<DetalleHistoriaClinica> DetalleHistoriaClinicas { get; set; } = new List<DetalleHistoriaClinica>();

    public virtual ICollection<Mascotum> Mascota { get; set; } = new List<Mascotum>();

    public virtual ICollection<Rol> RolIdRols { get; set; } = new List<Rol>();
}
