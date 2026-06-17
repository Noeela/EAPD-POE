using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS.API.Data;
using GLMS.API.Models;

namespace GLMS.API.Controllers
{
    /// <summary>
    /// Manages service requests linked to active contracts.
    /// </summary>
    [ApiController]
    [Route("api/requests")]
    [Produces("application/json")]
    public class RequestsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RequestsController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/requests
        /// <summary>Get all service requests.</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var requests = await _context.ServiceRequests
                .Include(r => r.Contract)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return Ok(requests);
        }

        // GET /api/requests/5
        /// <summary>Get a service request by ID.</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var request = await _context.ServiceRequests
                .Include(r => r.Contract)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
                return NotFound(new { message = $"Service request {id} not found." });

            return Ok(request);
        }

        // POST /api/requests
        /// <summary>Create a service request — only valid against Active contracts.</summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateServiceRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Business rule: contract must be Active
            var contract = await _context.Contracts.FindAsync(dto.ContractId);
            if (contract == null)
                return BadRequest(new { message = $"Contract {dto.ContractId} does not exist." });

            if (contract.Status != ContractStatus.Active)
                return BadRequest(new
                {
                    message = $"Service requests can only be raised against Active contracts. " +
                              $"Contract {dto.ContractId} is currently '{contract.Status}'."
                });

            // Auto-calculate ZAR
            var costZar = Math.Round(dto.CostUSD * dto.ExchangeRate, 2);

            var request = new ServiceRequest
            {
                ContractId   = dto.ContractId,
                Description  = dto.Description,
                CostUSD      = dto.CostUSD,
                CostZAR      = costZar,
                ExchangeRate = dto.ExchangeRate,
                Notes        = dto.Notes,
                Status       = RequestStatus.Pending,
                RequestDate  = DateTime.Now
            };

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
        }

        // PATCH /api/requests/5/status
        /// <summary>Update the status of a service request.</summary>
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] ContractStatusUpdateDto dto)
        {
            var request = await _context.ServiceRequests.FindAsync(id);
            if (request == null)
                return NotFound(new { message = $"Service request {id} not found." });

            if (!Enum.TryParse<RequestStatus>(dto.Status, true, out var newStatus))
                return BadRequest(new { message = $"Invalid status '{dto.Status}'." });

            request.Status = newStatus;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Request {id} updated to {newStatus}.", newStatus = newStatus.ToString() });
        }
    }
}
