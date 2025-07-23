using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.PermissionChecker
{
    public interface IPermissionCheckerService
    {
        Task<bool> HasPermissionAsync(int userId, string permissionCode);
    }
}
