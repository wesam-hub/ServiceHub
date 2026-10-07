using ServiceHub.Application.Common.Results;
using ServiceHub.Application.DTOS;
using ServiceHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Application.Interfaces
{
    public interface IServiceRequestRepository
    {
        Task<IEnumerable<ServiceRequest>> GetAllAsync();

        Task<ServiceRequest?> GetByIdAsync(int id);

        Task<IEnumerable<ServiceRequest>> GetByCreatedByUserIdAsync(
        string userId);

        Task<IEnumerable<ServiceRequest>> GetByAssignedTechnicianIdAsync(
        string userId);

        Task<PagedResult<ServiceRequest>> GetManagerRequestsAsync(int? statusId , int? requestTypeId, string? search , int pageNumber, int pageSize);

        // check if name already exists 
        Task<bool> ExistsByNameAsync(string name);

        Task AddAsync(ServiceRequest serviceRequest);

        Task UpdateAsync(ServiceRequest serviceRequest);

        Task DeleteAsync(ServiceRequest serviceRequest);

        Task<RequestSummaryDto> GetRequestSummaryAsync();

    }
}
