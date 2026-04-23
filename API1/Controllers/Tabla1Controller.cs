using Microsoft.AspNetCore.Mvc;
using API1.Data;
using API1.Models;
using Microsoft.EntityFrameworkCore;

namespace API1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Tabla1Controller : ControllerBase
    {
        private readonly AppDbContext _context;

        public Tabla1Controller(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/tabla1
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tabla1>>> GetTabla()
        {
            return await _context.Tabla1.ToListAsync();
        }

        // POST: api/tabla1
        [HttpPost]
        public async Task<ActionResult<Tabla1>> PostTabla(Tabla1 tabla)
        {
            _context.Tabla1.Add(tabla);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTabla), new { id = tabla.Id }, tabla);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> PutTabla(int id, Tabla1 tabla)
        {
            if (id != tabla.Id)
                return BadRequest();

            _context.Entry(tabla).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}