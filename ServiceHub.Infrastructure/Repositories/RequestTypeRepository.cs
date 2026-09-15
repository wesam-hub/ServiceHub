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
    public class RequestTypeRepository : IRequestTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public RequestTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task AddAsync(RequestType requestType)
        {
            await _context.RequestTypes.AddAsync(requestType);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(RequestType requestType)
        {
            var result = _context.RequestTypes.Remove(requestType);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.RequestTypes
                .AnyAsync(x => x.Name == name);
        }

        public async Task<IEnumerable<RequestType>> GetAllAsync()
        {
            var result = await _context.RequestTypes.ToListAsync();

            return result;
        }

        public Task<RequestType?> GetByIdAsync(int id)
        {
            var result = _context.RequestTypes.Where(r => r.Id == id).FirstOrDefaultAsync();

            return result;
        }

        public async Task UpdateAsync(RequestType requestType)
        {
            _context.RequestTypes.Update(requestType);

            await _context.SaveChangesAsync();

        }


    }
}
