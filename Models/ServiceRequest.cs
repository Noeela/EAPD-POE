using System;
using System.ComponentModel.DataAnnotations;

namespace GLMS.Models  // Make sure this matches your Contract model's namespace
{
    public enum RequestStatus
    {
        Pending,
        Approved,
        InProgress,
        Completed,
        Cancelled
    }

    public class ServiceRequest
    {
        public int Id { get; set; }

        [Required]
        public int ContractId { get; set; }

        // Reference to Contract model in the same namespace
        public virtual Contract Contract { get; set; }

        [Required]
        public string Description { get; set; }

        [Range(0, 9999999)]
        public decimal CostUSD { get; set; }

        public decimal CostZAR { get; set; }

        public decimal ExchangeRate { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        public DateTime RequestDate { get; set; } = DateTime.Now;

        public required string Notes { get; set; }
    }
}
