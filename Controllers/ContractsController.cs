using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS.Data;
using GLMS.Models;
using GLMS.Services;
namespace GLMS.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ApiService _api;
        private readonly IWebHostEnvironment _env;

        public ContractsController(ApiService api, IWebHostEnvironment env)
        {
            _api = api;
            _env = env;
        }

        public async Task<IActionResult> Index(string? status, DateTime? startDate, DateTime? endDate)
        {
            var contracts = await _api.GetContractsAsync(status, startDate, endDate);

            ViewBag.CurrentStatus = status;
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            return View(contracts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var contract = await _api.GetContractAsync(id);
            if (contract == null) return NotFound();
            return View(contract);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Clients = await _api.GetClientsAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Contract contract, IFormFile file)
        {
            // Handle PDF upload (still saved locally on MVC server)
            if (file != null)
            {
                var extension = Path.GetExtension(file.FileName).ToLower();
                if (extension != ".pdf")
                {
                    ModelState.AddModelError("file", "Only PDF files are allowed");
                }
                else
                {
                    var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploadsDir);
                    var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                    var filePath = Path.Combine(uploadsDir, fileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);
                    contract.FilePath = $"/uploads/{fileName}";
                }
            }

            ModelState.Remove("Client");
            ModelState.Remove("FilePath");
            ModelState.Remove("ClientId");
            ModelState.Remove("Client.Name");

            if (ModelState.IsValid)
            {
                var success = await _api.CreateContractAsync(contract);
                if (success)
                {
                    TempData["Success"] = "Contract created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                TempData["Error"] = "Failed to create contract. Please try again.";
            }

            ViewBag.Clients = await _api.GetClientsAsync();
            return View(contract);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _api.DeleteContractAsync(id);
            TempData[success ? "Success" : "Error"] = success
                ? "Contract deleted successfully!"
                : "Failed to delete contract.";

            return RedirectToAction(nameof(Index));
        }
    }
}
