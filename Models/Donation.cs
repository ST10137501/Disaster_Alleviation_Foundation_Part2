using System;
using System.ComponentModel.DataAnnotations;

namespace Disaster_Alleviation_Foundation.Models
{
    public class Donation
    {
        public int Id { get; set; }

        [Required]
        public string DonorId { get; set; } = string.Empty; // FK to user

        public ApplicationUser? Donor { get; set; }

        [Required]
        public string ResourceType { get; set; } = string.Empty;

        [Required]
        public int Quantity { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime DonatedAt { get; set; } = DateTime.UtcNow;
    }
}
