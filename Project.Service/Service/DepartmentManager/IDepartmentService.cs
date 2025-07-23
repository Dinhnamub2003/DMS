using Project.Data.Entity;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DepartmentManager
{
    public interface IDepartmentService
    {
        Task<Result<Department>> GetDepartmentsByUserId(int userId);
        Task<Result<List<Department>>> GetAllDepartmentsAsync(int pageIndex, int pageSize);
    }
}
