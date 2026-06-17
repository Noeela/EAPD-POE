using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS.Data;
using GLMS.Models;
using GLMS.Services;

namespace GLMS.Controllers
{
    public class RequestsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ICurrencyService _currencyService;  // Use interface instead of concrete class

        public RequestsController(AppDbContext context, ICurrencyService currencyService)  // Use interface
        {
            _context = context;
            _currencyService = currencyService;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _context.ServiceRequests
                .Include(r => r.Contract)
                .ThenInclude(c => c.Client)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View(requests);
        }

        public async Task<IActionResult> Create()
        {
            var activeContracts = await _context.Contracts
                .Include(c => c.Client)
                .Where(c => c.Status == ContractStatus.Active)
                .ToListAsync();

            ViewBag.ActiveContracts = activeContracts;
            ViewBag.CurrentRate = await _currencyService.GetUsdToZarRate();  // Call the method, not property

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ServiceRequest request)
        {
            var contract = await _context.Contracts.FindAsync(request.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("ContractId", "Contract not found");
            }
            else if (contract.Status != ContractStatus.Active)
            {
                ModelState.AddModelError("ContractId", $"Cannot create request - Contract is {contract.Status}. Only Active contracts are valid.");
            }

            if (ModelState.IsValid)
            {
                var rate = await _currencyService.GetUsdToZarRate();  // Call the method
                request.ExchangeRate = rate;
                request.CostZAR = request.CostUSD * rate;

                _context.ServiceRequests.Add(request);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Service request created! Cost: R{request.CostZAR:F2} ZAR (Rate: {rate:F2})";
                return RedirectToAction(nameof(Index));
            }

            var activeContracts = await _context.Contracts
                .Include(c => c.Client)
                .Where(c => c.Status == ContractStatus.Active)
                .ToListAsync();

            ViewBag.ActiveContracts = activeContracts;
            ViewBag.CurrentRate = await _currencyService.GetUsdToZarRate();  // Call the method

            return View(request);
        }
    }
}