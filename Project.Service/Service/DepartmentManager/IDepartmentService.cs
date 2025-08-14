using Project.Data.Entity;
using Project.Model.Model.DepartmentModel;
using Project.Service.Service.Paginiated;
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
        // Existing methods
        Task<Result<List<Department>>> GetDepartmentsByUserId(int userId, string? keyword = null);
        Task<Result<List<Department>>> GetAllDepartmentsAsync(int pageIndex, int pageSize);
        Task<Result<List<Department>>> GetDepartmentInOrganizationAsync(int userId);
        Task<Result<List<Department>>> GetDepartmentsByOrganizationIdAsync(int organizationId);
        
        // CRUD methods
       
        Task<Result<DepartmentViewModel>> GetDepartmentByIdAsync(int id);
        Task<Result<DepartmentViewModel>> CreateDepartmentAsync(DepartmentAddModel model, int createdBy);
        Task<Result<DepartmentViewModel>> UpdateDepartmentAsync(DepartmentUpdateModel model, int modifiedBy);
        Task<Result<bool>> SoftDeleteDepartmentAsync(int id, int deletedBy);
        Task<Result<bool>> RestoreDepartmentAsync(int id, int restoredBy);
        Task<Result<bool>> CanDeleteDepartmentAsync(int id, int createdBy); // Check if department can be deleted
        Task<Result<List<Department>>> GetListDepartmentManagement(int organizationId);
    }
}
