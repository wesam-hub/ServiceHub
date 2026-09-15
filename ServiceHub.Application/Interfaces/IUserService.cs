using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Application.Interfaces
{
    public interface IUserService
    {
        Task<bool> IsInRoleAsync(string userId,string roleName);
    }
}
