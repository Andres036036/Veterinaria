using Microsoft.AspNetCore.Mvc;
using VeterinariaAPI.Data;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MascotaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MascotaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Obtener()
        {
            return Ok(_context.Mascota.ToList());
        }

        [HttpPost]
        public IActionResult Guardar(Mascotum mascota)
        {
            _context.Mascota.Add(mascota);

            _context.SaveChanges();

            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult Editar(int id, Mascotum mascota)
        {
            var actual = _context.Mascota.Find(id);

            if (actual == null)
                return NotFound();

            actual.NombreMascota = mascota.NombreMascota;
            actual.Especie = mascota.Especie;
            actual.Raza = mascota.Raza;
            actual.Dueño = mascota.Dueño;

            _context.SaveChanges();

            return Ok();
        }

    }
}