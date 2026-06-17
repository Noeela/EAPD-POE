using System.ComponentModel.DataAnnotations;

namespace GLMS.API.Models
{
    // ── Enums ────────────────────────────────────────────────────────────────
    public enum ContractStatus { Draft, Active, Expired, OnHold }
    public enum RequestStatus  { Pending, Approved, InProgress, Completed, Cancelled }

    // ── Client ───────────────────────────────────────────────────────────────
    public class Client
    {
        public int    Id             { get; set; }
        public string Name           { get; set; } = string.Empty;
        public string ContactDetails { get; set; } = string.Empty;
        public string Region         { get; set; } = string.Empty;
    }

    // ── Contract ─────────────────────────────────────────────────────────────
    public class Contract
    {
        public int            Id           { get; set; }
        [Required] public string ClientName  { get; set; } = string.Empty;
        [Required] public int    ClientId    { get; set; }
        public Client?        Client       { get; set; }
        public DateTime       StartDate    { get; set; } = DateTime.Today;
        public DateTime       EndDate      { get; set; } = DateTime.Today.AddYears(1);
        public ContractStatus Status       { get; set; } = ContractStatus.Draft;
        public string?        ServiceLevel { get; set; }
        public string?        FilePath     { get; set; }
        public DateTime       CreatedAt    { get; set; } = DateTime.Now;
    }

    // ── ServiceRequest ────────────────────────────────────────────────────────
    public class ServiceRequest
    {
        public int           Id           { get; set; }
        [Required] public int ContractId  { get; set; }
        public Contract?     Contract     { get; set; }
        [Required] public string Description { get; set; } = string.Empty;
        [Range(0, 9999999)] public decimal CostUSD      { get; set; }
        public decimal       CostZAR      { get; set; }
        public decimal       ExchangeRate { get; set; }
        public RequestStatus Status       { get; set; } = RequestStatus.Pending;
        public DateTime      RequestDate  { get; set; } = DateTime.Now;
        public string?       Notes        { get; set; }
    }

    // ── DTOs ──────────────────────────────────────────────────────────────────
    public class ContractStatusUpdateDto
    {
        [Required] public string Status { get; set; } = string.Empty;
    }

    public class CreateContractDto
    {
        [Required] public string ClientName  { get; set; } = string.Empty;
        [Required] public int    ClientId    { get; set; }
        public DateTime          StartDate   { get; set; } = DateTime.Today;
        public DateTime          EndDate     { get; set; } = DateTime.Today.AddYears(1);
        public ContractStatus    Status      { get; set; } = ContractStatus.Draft;
        public string?           ServiceLevel{ get; set; }
    }

    public class CreateServiceRequestDto
    {
        [Required] public int    ContractId   { get; set; }
        [Required] public string Description  { get; set; } = string.Empty;
        [Range(0, 9999999)] public decimal CostUSD { get; set; }
        public decimal           ExchangeRate { get; set; } = 18.50m;
        public string?           Notes        { get; set; }
    }
}
