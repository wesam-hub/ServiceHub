using ServiceHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Application.Interfaces
{
    public interface IRequestHistoryRepository
    {
        Task AddAsync(RequestHistory history);

        Task<IEnumerable<RequestHistory>> GetByRequestIdAsync(
            int serviceRequestId);
    }
}
