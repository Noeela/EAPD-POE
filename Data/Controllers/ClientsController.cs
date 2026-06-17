using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS.API.Data;
using GLMS.API.Models;

namespace GLMS.API.Controllers
{
    /// <summary>
    /// Manages logistics clients.
    /// </summary>
    [ApiController]
    [Route("api/clients")]
    [Produces("application/json")]
    public class ClientsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientsController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/clients
        /// <summary>Get all clients.</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _context.Clients.ToListAsync();
            return Ok(clients);
        }

        // GET /api/clients/5
        /// <summary>Get a client by ID.</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return NotFound(new { message = $"Client {id} not found." });

            return Ok(client);
        }

        // POST /api/clients
        /// <summary>Create a new client.</summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Client client)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = client.Id }, client);
        }

        // DELETE /api/clients/5
        /// <summary>Delete a client.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return NotFound(new { message = $"Client {id} not found." });

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Client {id} deleted." });
        }
    }
}
