using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Application.DTOS
{
    public class RequestSummaryDto
    {
        public int TotalRequests { get; set; }

        public int Submitted { get; set; }

        public int Assigned { get; set; }

        public int InProgress { get; set; }

        public int Completed { get; set; }
    }
}
