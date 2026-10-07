using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Application.DTOS
{
    public class AiRequestAnalysisDto
    {
        public string SuggestedRequestType { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;
    }
}
