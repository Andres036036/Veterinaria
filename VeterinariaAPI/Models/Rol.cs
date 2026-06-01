using System;
using System.Collections.Generic;

namespace VeterinariaAPI.Models;

public partial class Rol
{
    public int IdRol { get; set; }

    public string? NombreRol { get; set; }

    public virtual ICollection<Persona> PersonasDocPersonas { get; set; } = new List<Persona>();
}
