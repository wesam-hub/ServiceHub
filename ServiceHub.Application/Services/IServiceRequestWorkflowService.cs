using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Application.Common.Results
{
    public interface IServiceRequestWorkflowService
    {
        //Task<OperationResult> SubmitAsync(int id);

        Task<OperationResult> ApproveAsync(int id);

        Task<OperationResult> RejectAsync(int id);

        Task<OperationResult> AssignAsync(int requestId,string technicianId);

        Task<OperationResult> StartAsync(int requestId, string technicianId);

        Task<OperationResult> CompleteAsync(int requestId, string technicianId);
    }
}
