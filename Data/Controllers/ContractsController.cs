using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS.API.Data;
using GLMS.API.Models;

namespace GLMS.API.Controllers
{
    /// <summary>
    /// Manages freight contracts — create, retrieve, filter, and update status.
    /// </summary>
    [ApiController]
    [Route("api/contracts")]
    [Produces("application/json")]
    public class ContractsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContractsController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/contracts?status=Active&startDate=2024-01-01&endDate=2025-01-01
        /// <summary>Get all contracts with optional filtering.</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string?   status    = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate   = null)
        {
            var query = _context.Contracts
                .Include(c => c.Client)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) &&
                Enum.TryParse<ContractStatus>(status, true, out var statusEnum))
            {
                query = query.Where(c => c.Status == statusEnum);
            }

            if (startDate.HasValue)
                query = query.Where(c => c.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(c => c.EndDate <= endDate.Value);

            var contracts = await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return Ok(contracts);
        }

        // GET /api/contracts/5
        /// <summary>Get a single contract by ID.</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contract == null)
                return NotFound(new { message = $"Contract {id} not found." });

            return Ok(contract);
        }

        // POST /api/contracts
        /// <summary>Create a new contract.</summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateContractDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validate client exists
            var client = await _context.Clients.FindAsync(dto.ClientId);
            if (client == null)
                return BadRequest(new { message = $"Client {dto.ClientId} does not exist." });

            var contract = new Contract
            {
                ClientName   = dto.ClientName,
                ClientId     = dto.ClientId,
                StartDate    = dto.StartDate,
                EndDate      = dto.EndDate,
                Status       = dto.Status,
                ServiceLevel = dto.ServiceLevel,
                CreatedAt    = DateTime.Now
            };

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = contract.Id }, contract);
        }

        // PATCH /api/contracts/5/status
        /// <summary>Approve or decline (update status) of a contract.</summary>
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] ContractStatusUpdateDto dto)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null)
                return NotFound(new { message = $"Contract {id} not found." });

            if (!Enum.TryParse<ContractStatus>(dto.Status, true, out var newStatus))
                return BadRequest(new { message = $"Invalid status '{dto.Status}'. Valid values: Draft, Active, Expired, OnHold." });

            contract.Status = newStatus;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message    = $"Contract {id} status updated to {newStatus}.",
                contractId = id,
                newStatus  = newStatus.ToString()
            });
        }

        // DELETE /api/contracts/5
        /// <summary>Delete a contract by ID.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null)
                return NotFound(new { message = $"Contract {id} not found." });

            _context.Contracts.Remove(contract);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Contract {id} deleted successfully." });
        }
    }
}
