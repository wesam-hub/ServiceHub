using Microsoft.EntityFrameworkCore;
using ServiceHub.Application.Common.Results;
using ServiceHub.Application.DTOS;
using ServiceHub.Application.Interfaces;
using ServiceHub.Domain.Constants;
using ServiceHub.Domain.Entities;
using ServiceHub.Infrastructure.Data;
using ServiceHub.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ServiceHub.Infrastructure.Repositories
{
    public class ServiceRequestRepository : IServiceRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public ServiceRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(ServiceRequest serviceRequest)
        {
            await _context.ServiceRequests.AddAsync(serviceRequest);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(ServiceRequest serviceRequest)
        {
            var result = _context.ServiceRequests.Remove(serviceRequest);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.ServiceRequests
                .AnyAsync(x => x.Title == name);
        }

        public async Task<IEnumerable<ServiceRequest>> GetAllAsync()
        {
            var result = await _context.ServiceRequests
                .Include(x => x.RequestType)
                .Include(x => x.Status)
                .ToListAsync();

            return result;
        }

        public Task<ServiceRequest?> GetByIdAsync(int id)
        {
            var result = _context.ServiceRequests
                .Include(x => x.RequestType)
                .Include(x => x.Status)
                .FirstOrDefaultAsync(x => x.Id == id);

            return result;
        }

        public async Task UpdateAsync(ServiceRequest serviceRequest)
        {
            _context.ServiceRequests.Update(serviceRequest);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ServiceRequest>>
         GetByCreatedByUserIdAsync(string userId)
        {
            return await _context.ServiceRequests
                .Include(x => x.RequestType)
                .Include(x => x.Status)
                .Where(x => x.CreatedByUserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<ServiceRequest>> GetByAssignedTechnicianIdAsync(string userId)
        {
            return await _context.ServiceRequests
                .Include(x => x.RequestType)
                .Include(x => x.Status)
                .Where(x => x.AssignedTechnicianId == userId)
                .ToListAsync();
        }

        public async Task<PagedResult<ServiceRequest>> GetManagerRequestsAsync(int? statusId, int? requestTypeId, string? search , int pageNumber, int pageSize)
        {
            var query =   _context.ServiceRequests
                .Include(x => x.RequestType)
                .Include(x => x.Status)
                .Where(x =>
                    x.StatusId == RequestStatusIds.Submitted ||
                    x.StatusId == RequestStatusIds.Assigned ||
                    x.StatusId == RequestStatusIds.InProgress)
                 .AsQueryable();

            if (statusId.HasValue)
            {
                query = query.Where(x =>
                    x.StatusId == statusId.Value);
            }

            if (requestTypeId.HasValue)
            {
                query = query.Where(x =>
                    x.RequestTypeId == requestTypeId.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.Title.Contains(search) || x.Description.Contains(search));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<ServiceRequest>
            {
                Items = items,
                TotalCount = totalCount
            };
        }

        public async Task<RequestSummaryDto> GetRequestSummaryAsync()
        {
            var totalRequests =
                await _context.ServiceRequests.CountAsync();

            var submitted =
                await _context.ServiceRequests.CountAsync(
                    x => x.StatusId == RequestStatusIds.Submitted);

            var assigned =
                await _context.ServiceRequests.CountAsync(
                    x => x.StatusId == RequestStatusIds.Assigned);

            var inProgress =
                await _context.ServiceRequests.CountAsync(
                    x => x.StatusId == RequestStatusIds.InProgress);

            var completed =
                await _context.ServiceRequests.CountAsync(
                    x => x.StatusId == RequestStatusIds.Completed);

            return new RequestSummaryDto
            {
                TotalRequests = totalRequests,
                Submitted = submitted,
                Assigned = assigned,
                InProgress = inProgress,
                Completed = completed
            };
        }
    }
}
