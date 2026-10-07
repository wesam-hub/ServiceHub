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
    public class RequestHistoryRepository : IRequestHistoryRepository
    {
        private readonly ApplicationDbContext _context;

        public RequestHistoryRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RequestHistory history)
        {
            await _context.RequestHistories.AddAsync(history);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<RequestHistory>>
            GetByRequestIdAsync(int serviceRequestId)
        {
            return await _context.RequestHistories
                .Where(x =>
                    x.ServiceRequestId == serviceRequestId)
                .OrderBy(x => x.PerformedAt)
                .ToListAsync();
        }
    }
}
