using BackendTestDotNetAV.Api.Data;
using BackendTestDotNetAV.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BackendTestDotNetAV.Api.DTOs;

namespace BackendTestDotNetAV.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MarcasAutosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MarcasAutosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/marcasautos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MarcaAutoDto>>> GetAll()
        {
            var marcas = await _context.MarcasAutos
                .Select(m => new MarcaAutoDto { Id = m.Id, Nombre = m.Nombre })
                .ToListAsync();

            return Ok(marcas);
        }


        // GET: api/marcasautos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<MarcaAutoDto>> GetById(int id)
        {
            var marca = await _context.MarcasAutos.FindAsync(id);
            if (marca == null)
                return NotFound();

            var dto = new MarcaAutoDto { Id = marca.Id, Nombre = marca.Nombre };
            return Ok(dto);
        }


        // POST: api/marcasautos
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] MarcaAuto nuevaMarca)
        {
            if (nuevaMarca == null || string.IsNullOrWhiteSpace(nuevaMarca.Nombre))
                return BadRequest("El nombre de la marca es obligatorio.");

            _context.MarcasAutos.Add(nuevaMarca);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = nuevaMarca.Id }, nuevaMarca);
        }

        // PUT: api/marcasautos/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] MarcaAuto marcaActualizada)
        {
            if (id != marcaActualizada.Id)
                return BadRequest("El ID no coincide con el objeto enviado.");

            var marca = await _context.MarcasAutos.FindAsync(id);
            if (marca == null)
                return NotFound();

            marca.Nombre = marcaActualizada.Nombre;
            _context.Entry(marca).State = EntityState.Modified;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/marcasautos/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var marca = await _context.MarcasAutos.FindAsync(id);
            if (marca == null)
                return NotFound();

            _context.MarcasAutos.Remove(marca);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
