using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ServiceHub.Application.Common.Results;
using ServiceHub.Application.DTOS;
using ServiceHub.Application.Interfaces;
using ServiceHub.Domain.Constants;
using ServiceHub.Domain.Entities;
using System.Security.Claims;

namespace ServiceHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceRequestsController : ControllerBase
    {
        private readonly IServiceRequestRepository _serviceRequestRepository;

        private readonly IRequestTypeRepository _requestTypeRepository;

        private readonly IValidator<SaveServiceRequestDto> _Validator;

        private readonly IServiceRequestWorkflowService _workflowService;

        private readonly IUserService _userService;

        private readonly IRequestHistoryRepository _requestHistoryRepository;

        public ServiceRequestsController(
            IServiceRequestRepository serviceRequestRepository, 
            IRequestTypeRepository requestTypeRepository,
            IValidator<SaveServiceRequestDto> validator,
            IServiceRequestWorkflowService workflowService,
            IUserService userService,
            IRequestHistoryRepository requestHistoryRepository)
        {
            _serviceRequestRepository = serviceRequestRepository;
            _requestTypeRepository = requestTypeRepository;
            _Validator = validator;
            _workflowService = workflowService;
            _userService = userService;
            _requestHistoryRepository = requestHistoryRepository;
        }


        //[Authorize(Roles = "Employee")]
        //[HttpPost("{id}/Submit")]
        //public async Task<IActionResult> Submit(int id)
        //{
        //    var result = await _workflowService.SubmitAsync(id);

        //    if (!result.IsSuccess)
        //    {
        //        return BadRequest(result.Message);
        //    }

        //    return Ok(result.Message);
        //}


        [HttpGet("test-error")]
        

        [Authorize(Roles = "Admin")]
        [HttpGet("GetTechnicians")]
        public async Task<ActionResult> GetTechnicians()
        {
            var technicians = await _userService.GetUsersInRoleAsync("Technician");

            return Ok(technicians);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost("{requestId}/assign/{technicianId}")]
        public async Task<IActionResult> Assign(int requestId,string technicianId)
        {
            var result =
                await _workflowService.AssignAsync(
                    requestId,
                    technicianId);

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Message);
        }


        [Authorize(Roles = "Technician")]
        [HttpPost("{requestId}/start")]
        public async Task<IActionResult> Start(int requestId)
        {
            var technicianId =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(technicianId))
            {
                return Unauthorized();
            }

            var result =
                await _workflowService.StartAsync(
                    requestId,
                    technicianId);

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Message);
        }


        [Authorize(Roles = "Technician")]
        [HttpPost("{requestId}/complete")]
        public async Task<IActionResult> Complete(int requestId)
        {
            var technicianId =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(technicianId))
            {
                return Unauthorized();
            }

            var result =
                await _workflowService.CompleteAsync(
                    requestId,
                    technicianId);

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Message);
        }


        [Authorize(Roles = "Manager")]
        [HttpPost("{id}/Approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var result = await _workflowService.ApproveAsync(id);

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Message);
        }


        [Authorize(Roles = "Manager")]
        [HttpPost("{id}/Reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var result = await _workflowService.RejectAsync(id);

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Message);
        }



        [Authorize(Roles = "Employee")]
        [HttpPost("CreateServiceRequest")]
        public async Task<IActionResult> Create(SaveServiceRequestDto dto)
        {
            var validationResult = await _Validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.FindFirstValue(ClaimTypes.Name);

            if (dto.RequestTypeId > 0)
            {
                var requestType =
                    await _requestTypeRepository.GetByIdAsync(dto.RequestTypeId);

                if (requestType == null)
                {
                    return BadRequest("Invalid request type.");
                }
            }

            var exists = await _serviceRequestRepository.ExistsByNameAsync(dto.Title);

            if (exists)
            {
                return BadRequest("service request already exists.");
            }

            var serviceRequest = new ServiceRequest
            {
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                RequestTypeId = dto.RequestTypeId,

                StatusId = RequestStatusIds.Submitted,

                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = userId,
                
            };

            await _serviceRequestRepository.AddAsync(serviceRequest);

            await _requestHistoryRepository.AddAsync(
            new RequestHistory
            {
                ServiceRequestId = serviceRequest.Id,
                Action = "Created",
                FromStatusId = null,
                ToStatusId = RequestStatusIds.Submitted,
                PerformedByUserId = userId,
                PerformedAt = DateTime.UtcNow
            });

            var serviceRequestById =
                await _serviceRequestRepository.GetByIdAsync(serviceRequest.Id);

            var serviceRequestDto = new ServiceRequestDto
            {
                Id = serviceRequestById.Id,
                Title = serviceRequestById.Title,
                Description = serviceRequestById.Description,
                RequestTypeId = serviceRequestById.RequestTypeId,
                RequestTypeName = serviceRequestById.RequestType.Name,
                StatusId = serviceRequestById.StatusId,
                StatusName = serviceRequestById.Status.Name,
                CreatedAt = serviceRequestById.CreatedAt.ToLocalTime()
                .ToString("yyyy-MM-dd HH:mm:ss"),
                CreatedByUserId = userId,
                Username = userName
                
            };

            return Ok(serviceRequestDto);
        }

        [Authorize(Roles = "Employee")]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var serviceRequests =
                await _serviceRequestRepository.GetAllAsync();

            var result = new List<ServiceRequestDto>();

            foreach (var request in serviceRequests)
            {
                var createdByUserName =
                    await _userService.GetUserNameByIdAsync(
                        request.CreatedByUserId);

                string? assignedTechnicianName = null;

                if (!string.IsNullOrEmpty(
                    request.AssignedTechnicianId))
                {
                    assignedTechnicianName =
                        await _userService.GetUserNameByIdAsync(
                            request.AssignedTechnicianId);
                }

                result.Add(new ServiceRequestDto
                {
                    Id = request.Id,

                    Title = request.Title,
                    Description = request.Description,

                    RequestTypeId = request.RequestTypeId,
                    RequestTypeName = request.RequestType.Name,

                    StatusId = request.StatusId,
                    StatusName = request.Status.Name,

                    CreatedByUserId =
                        request.CreatedByUserId,

                    Username =
                        createdByUserName ?? "",

                    AssignedTechnicianId =
                        request.AssignedTechnicianId,

                    AssignedTechnicianName =
                        assignedTechnicianName,

                    CreatedAt = request.CreatedAt
                        .ToLocalTime()
                        .ToString("yyyy-MM-dd HH:mm:ss")
                });
            }

            return Ok(result);
        }


        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var serviceRequest =
                await _serviceRequestRepository.GetByIdAsync(id);

            if (serviceRequest == null)
            {
                return NotFound("Service request not found.");
            }

            if (User.IsInRole("Employee") &&
                serviceRequest.CreatedByUserId != userId)
            {
                return Forbid();
            }

            if (User.IsInRole("Technician") &&
                serviceRequest.AssignedTechnicianId != userId)
            {
                return Forbid();
            }

            var result =  await MapToDtoAsync(serviceRequest);

            return Ok(result);
        }



        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, SaveServiceRequestDto dto)
        {
            var validationResult = await _Validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var serviceRequest =
                await _serviceRequestRepository.GetByIdAsync(id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            var requestType =
                await _requestTypeRepository.GetByIdAsync(dto.RequestTypeId);

            if (requestType == null)
            {
                return BadRequest("Invalid request type.");
            }

            serviceRequest.Title = dto.Title.Trim();
            serviceRequest.Description = dto.Description.Trim();
            serviceRequest.RequestTypeId = dto.RequestTypeId;

            await _serviceRequestRepository.UpdateAsync(serviceRequest);

            var updatedRequest =
                await _serviceRequestRepository.GetByIdAsync(id);

            var result = new ServiceRequestDto
            {
                Id = updatedRequest!.Id,
                Title = updatedRequest.Title,
                Description = updatedRequest.Description,
                RequestTypeId = updatedRequest.RequestTypeId,
                RequestTypeName = updatedRequest.RequestType.Name,
                StatusId = updatedRequest.StatusId,
                StatusName = updatedRequest.Status.Name,
                CreatedAt = updatedRequest.CreatedAt.ToLocalTime()
                .ToString("yyyy-MM-dd HH:mm:ss")
            };

            return Ok(result);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var serviceRequest =
                await _serviceRequestRepository.GetByIdAsync(id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            await _serviceRequestRepository.DeleteAsync(serviceRequest);

            return Ok("SR removed successfully");
        }


        [Authorize(Roles = "Employee")]
        [HttpGet("my-requests")]
        public async Task<IActionResult> GetMyRequests()
        {
            var userId =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var serviceRequests =
                await _serviceRequestRepository
                    .GetByCreatedByUserIdAsync(userId);

            var result = new List<ServiceRequestDto>();

            foreach (var request in serviceRequests)
            {
                result.Add(
                    await MapToDtoAsync(request));
            }

            return Ok(result);
        }


        [Authorize(Roles = "Technician")]
        [HttpGet("assigned-to-me")]
        public async Task<IActionResult> GetAssignedToMe()
        {
            var technicianId =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            var technicianName =
                User.FindFirstValue(
                    ClaimTypes.Name);

            if (string.IsNullOrEmpty(technicianId))
            {
                return Unauthorized();
            }

            var serviceRequests =
                await _serviceRequestRepository
                    .GetByAssignedTechnicianIdAsync(
                        technicianId);

            var result = new List<ServiceRequestDto>();

            foreach (var request in serviceRequests)
            {
                result.Add(
                    await MapToDtoAsync(request));
            }

            return Ok(result);
        }

        [Authorize(Roles = "Manager")]
        [HttpGet("manager-requests")]
        public async Task<IActionResult> GetManagerRequests([FromQuery] int? statusId, [FromQuery] int? requestTypeId, [FromQuery] string? search , [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1)
            {
                return BadRequest(
                    "Page number must be greater than zero.");
            }

            if (pageSize < 1 || pageSize > 100)
            {
                return BadRequest(
                    "Page size must be between 1 and 100.");
            }

            var serviceRequests =
                await _serviceRequestRepository
                    .GetManagerRequestsAsync(statusId, requestTypeId, search, pageNumber, pageSize);

            var result = new List<ServiceRequestDto>();

            foreach (var request in serviceRequests.Items)
            {
                result.Add(await MapToDtoAsync(request));
            }


            var totalPages =
            (int)Math.Ceiling(
            serviceRequests.TotalCount / (double)pageSize);

            return Ok(new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = serviceRequests.TotalCount,
                TotalPages = totalPages,
                Data = result
            });
        }


        private async Task<ServiceRequestDto> MapToDtoAsync(ServiceRequest request)
        {
            var createdByUserName =
                await _userService.GetUserNameByIdAsync(
                    request.CreatedByUserId);

            string? technicianName = null;

            if (!string.IsNullOrEmpty(request.AssignedTechnicianId))
            {
                technicianName =
                    await _userService.GetUserNameByIdAsync(
                        request.AssignedTechnicianId);
            }

            return new ServiceRequestDto
            {
                Id = request.Id,
                Title = request.Title,
                Description = request.Description,

                RequestTypeId = request.RequestTypeId,
                RequestTypeName = request.RequestType.Name,

                StatusId = request.StatusId,
                StatusName = request.Status.Name,

                CreatedByUserId = request.CreatedByUserId,
                Username = createdByUserName ?? "",

                AssignedTechnicianId =
                    request.AssignedTechnicianId,

                AssignedTechnicianName =
                    technicianName,

                CreatedAt = request.CreatedAt
                    .ToLocalTime()
                    .ToString("yyyy-MM-dd HH:mm:ss")
            };
        }


        [Authorize(Roles = "Manager")]
        [HttpGet("summary")]
        public async Task<IActionResult> GetRequestSummary()
        {
            var result =
                await _serviceRequestRepository
                    .GetRequestSummaryAsync();

            return Ok(result);
        }

    }

    
}
