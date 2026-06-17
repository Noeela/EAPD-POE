using System.ComponentModel.DataAnnotations;

namespace GLMS.Models
{
    public enum ContractStatus { Draft, Active, Expired, OnHold }

    public class Contract
    {
        public int Id { get; set; }

        [Required]
        public string ClientName { get; set; }

        [Required]
        public int ClientId { get; set; }

        public Client Client { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; } = DateTime.Today.AddYears(1);

        public ContractStatus Status { get; set; } = ContractStatus.Draft;

        public string ServiceLevel { get; set; }

        public string FilePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
