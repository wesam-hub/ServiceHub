using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Application.DTOS
{
    public class ServiceRequestDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int RequestTypeId { get; set; }

        public string RequestTypeName { get; set; } = string.Empty;

        public int StatusId { get; set; }

        public string StatusName { get; set; } = string.Empty;

        public string CreatedAt { get; set; } = string.Empty;

        public string CreatedByUserId { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string? AssignedTechnicianId { get; set; }
        public string? AssignedTechnicianName { get; set; }
    }
}
