using ServiceHub.Application.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Application.Interfaces.Ai
{
    public interface IAiService
    {
        Task<AiRequestAnalysisDto> AnalyzeRequestAsync(
       string title,
       string description);
    }
}
