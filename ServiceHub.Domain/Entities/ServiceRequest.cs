using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Domain.Entities
{
    public class ServiceRequest
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;


        public int RequestTypeId { get; set; }

        public RequestType RequestType { get; set; } = null!;


        public int StatusId { get; set; }

        public RequestStatus Status { get; set; } = null!;


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string CreatedByUserId { get; set; } = string.Empty;

        public string? AssignedTechnicianId { get; set; }
    }
}
