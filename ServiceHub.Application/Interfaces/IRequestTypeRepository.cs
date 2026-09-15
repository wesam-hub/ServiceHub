using ServiceHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Application.Interfaces
{
    public interface IRequestTypeRepository
    {
        Task<IEnumerable<RequestType>> GetAllAsync();

        Task<RequestType?> GetByIdAsync(int id);

        // check if name already exists 
        Task<bool> ExistsByNameAsync(string name);

        Task AddAsync(RequestType requestType);

        Task UpdateAsync(RequestType requestType);

        Task DeleteAsync(RequestType requestType);
    }
}
