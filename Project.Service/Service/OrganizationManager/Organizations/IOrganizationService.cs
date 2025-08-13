using Project.Data.Entity;
using Project.Shared.Common; // Giữ nguyên nếu Result<T> vẫn ở đây
using System.Collections.Generic;
using System.Threading.Tasks;
using Project.Model.Model.OrganizationModel.OrganizationModel;
using Project.Service.Service.Paginiated; // THÊM DÒNG NÀY

namespace Project.Service.Service.OrganizationManager.Organizations
{
    public interface IOrganizationService
    {
        Task<Result<List<Organization>>> GetOrganizationByUser(int userId, string? keyword = null);
        Task<Result<int>> GetOrganizationIdByUser(int userId);
        Task<Result<Organization>> GetCurrentOrganizationIdByUser(int userId);

        // NEW CRUD Operations
        Task<Result<Organization>> CreateOrganizationAsync(OrganizationCreateModel model);
        Task<Result<Organization>> GetOrganizationByIdAsync(int organizationId);
        // THAY ĐỔI KIỂU TRẢ VỀ TẠI ĐÂY
        Task<Result<PaginatedList<Organization>>> GetOrganizationsAsync(string searchTerm = null, int pageIndex = 1, int pageSize = 10);
        Task<Result<Organization>> UpdateOrganizationAsync(int organizationId, OrganizationUpdateModel model);
        Task<Result<bool>> DeleteOrganizationAsync(int organizationId);
    }
}
