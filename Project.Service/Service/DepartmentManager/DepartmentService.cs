using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DepartmentManager
{
    public class DepartmentService(IUnitOfWork unitOfWork) : IDepartmentService
    {
        public async Task<Result<Department>> GetDepartmentsByUserId(int userId)
        {
            try
            {
                var departments = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == userId)
                    .Select(u => u.Department)
                    .FirstOrDefaultAsync();
                if(departments == null)
                {
                    return Result<Department>.Failure("No departments found for the specified user.");
                }
                return Result<Department>.Success(departments);
            }
            catch (Exception ex)
            {
                return Result<Department>.Failure($"Error fetching departments: {ex.Message}");
            }
        }
    }
}
