using System;
using System.ComponentModel.DataAnnotations;

namespace Disaster_Alleviation_Foundation.Models
{
    public class TaskAssignment
    {
        public int Id { get; set; }

        [Required]
        public int VolunteerId { get; set; }

        public Volunteer? Volunteer { get; set; }

        [Required]
        public string TaskName { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public DateTime ScheduleDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
