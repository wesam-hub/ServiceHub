using Microsoft.EntityFrameworkCore;
using ServiceHub.Application.Interfaces;
using ServiceHub.Domain.Entities;
using ServiceHub.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
