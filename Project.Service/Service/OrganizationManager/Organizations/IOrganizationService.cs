using Project.Data.Entity;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.OrganizationManager.Organizations
{
    public interface IOrganizationService
    {

        Task<Result<List<Organization>>> GetOrganizationByUser(int userId, string? keyword = null);
        Task<Result<int>> GetOrganizationIdByUser(int userId);
        Task<Result<Organization>> GetCurrentOrganizationIdByUser(int userId);

    }
}
