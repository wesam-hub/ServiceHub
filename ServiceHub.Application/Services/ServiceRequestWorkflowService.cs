using ServiceHub.Application.Interfaces;
using ServiceHub.Domain.Constants;

namespace ServiceHub.Application.Common.Results
{
    public class ServiceRequestWorkflowService : IServiceRequestWorkflowService
    {
        private readonly IServiceRequestRepository _repository;
        private readonly IUserService _userService;

        public ServiceRequestWorkflowService(
            IServiceRequestRepository repository, IUserService userService)
        {
            _repository = repository;
            _userService = userService;
        }

        public async Task<OperationResult> ApproveAsync(int id)
        {
            var serviceRequest =
                await _repository.GetByIdAsync(id);

            if (serviceRequest == null)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message = "Service Request not found."
                };
            }

            if (serviceRequest.StatusId != RequestStatusIds.Submitted)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message = "Only submit requests can be approved."
                };
            }

            serviceRequest.StatusId =
                RequestStatusIds.Approved;

            await _repository.UpdateAsync(serviceRequest);

            return new OperationResult
            {
                IsSuccess = true,
                Message = "Service Request approved successfully."
            };
        }

        public async Task<OperationResult> AssignAsync(int requestId,string technicianId)
        {
            var serviceRequest =
                await _repository.GetByIdAsync(requestId);

            if (serviceRequest == null)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message = "Request not found."
                };
            }

            if (serviceRequest.StatusId !=
                RequestStatusIds.Submitted)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message =
                        "Only submitted requests can be assigned."
                };
            }

            var isTechnician =
                await _userService.IsInRoleAsync(
                    technicianId,
                    "Technician");

            if (!isTechnician)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message =
                        "Selected user is not a technician."
                };
            }

            serviceRequest.AssignedTechnicianId =
                technicianId;

            serviceRequest.StatusId =
                RequestStatusIds.Assigned;

            await _repository.UpdateAsync(serviceRequest);

            return new OperationResult
            {
                IsSuccess = true,
                Message =
                    "Technician assigned successfully."
            };
        }

        public async Task<OperationResult> CompleteAsync(int requestId, string technicianId)
        {
            var serviceRequest =
                await _repository.GetByIdAsync(requestId);

            if (serviceRequest == null)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message = "Request not found."
                };
            }

            if (serviceRequest.StatusId !=
                RequestStatusIds.InProgress)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message =
                        "Only inprogress requests can be completed."
                };
            }

            if (serviceRequest.AssignedTechnicianId !=
                technicianId)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message =
                        "This request is not assigned to you."
                };
            }

            serviceRequest.StatusId =
                RequestStatusIds.Completed;

            await _repository.UpdateAsync(serviceRequest);

            return new OperationResult
            {
                IsSuccess = true,
                Message =
                    "Request completed successfully."
            };
        }

        public async Task<OperationResult> RejectAsync(int id)
        {
            var serviceRequest = await _repository.GetByIdAsync(id);

            if (serviceRequest == null)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message = "Service Request not found."
                };
            }

            if (serviceRequest.StatusId != RequestStatusIds.Submitted)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message = "Only submit requests can be rejected."
                };
            }

            serviceRequest.StatusId =
                RequestStatusIds.Rejected;

            await _repository.UpdateAsync(serviceRequest);

            return new OperationResult
            {
                IsSuccess = true,
                Message = "Service Request rejected successfully."
            };
        }

        public async Task<OperationResult> StartAsync(int requestId, string technicianId)
        {
            var serviceRequest =
                await _repository.GetByIdAsync(requestId);

            if (serviceRequest == null)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message = "Request not found."
                };
            }

            if (serviceRequest.StatusId !=
                RequestStatusIds.Assigned)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message =
                        "Only assigned requests can be started."
                };
            }

            if (serviceRequest.AssignedTechnicianId !=
                technicianId)
            {
                return new OperationResult
                {
                    IsSuccess = false,
                    Message =
                        "This request is not assigned to you."
                };
            }

            serviceRequest.StatusId =
                RequestStatusIds.InProgress;

            await _repository.UpdateAsync(serviceRequest);

            return new OperationResult
            {
                IsSuccess = true,
                Message =
                    "Request started successfully."
            };
        }

        //public async Task<OperationResult> SubmitAsync(int id)
        //{
        //    var serviceRequest =
        //        await _repository.GetByIdAsync(id);

        //    if (serviceRequest == null)
        //    {
        //        return new OperationResult
        //        {
        //            IsSuccess = false,
        //            Message = "Service Request not found."
        //        };
        //    }

        //    if (serviceRequest.StatusId != RequestStatusIds.Draft)
        //    {
        //        return new OperationResult
        //        {
        //            IsSuccess = false,
        //            Message = "Only draft requests can be submitted."
        //        };
        //    }

        //    serviceRequest.StatusId =
        //        RequestStatusIds.Submitted;

        //    await _repository.UpdateAsync(serviceRequest);

        //    return new OperationResult
        //    {
        //        IsSuccess = true,
        //        Message = "Request submitted successfully."
        //    };
        //}
    }
}