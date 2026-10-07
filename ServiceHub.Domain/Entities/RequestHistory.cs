using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Domain.Entities
{
    public class RequestHistory
    {
        public int Id { get; set; }

        public int ServiceRequestId { get; set; }

        public string Action { get; set; } = string.Empty;

        public int? FromStatusId { get; set; }

        public int? ToStatusId { get; set; }

        public string PerformedByUserId { get; set; } = string.Empty;

        public DateTime PerformedAt { get; set; } = DateTime.UtcNow;

        public ServiceRequest ServiceRequest { get; set; } = null!;
    }
}
