using Project.Data.Entity;
using Project.Shared.Common; // Giữ nguyên nếu Result<T> vẫn ở đây
using System.Collections.Generic;
using System.Threading.Tasks;
using Project.Model.Model.OrganizationModel.OrganizationModel;
using Project.Service.Service.Paginiated; // THÊM DÒNG NÀY
using Project.Model.Model.DocumentModel;
using Project.Data.Enum;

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

        // NEW: API để xem công văn trong Organization
        Task<Result<OrganizationDocumentSummaryModel>> GetOrganizationDocumentSummaryAsync(int organizationId);
        Task<Result<PaginatedList<DocumentShareViewModel>>> GetOrganizationPendingDocumentsAsync(int organizationId, int pageIndex = 1, int pageSize = 10);
        Task<Result<PaginatedList<DocumentShareViewModel>>> GetOrganizationProcessingDocumentsAsync(int organizationId, int pageIndex = 1, int pageSize = 10);
        Task<Result<PaginatedList<DocumentShareViewModel>>> GetOrganizationFinishedDocumentsAsync(int organizationId, int pageIndex = 1, int pageSize = 10);
        Task<Result<PaginatedList<DocumentShareViewModel>>> GetOrganizationDocumentsByTypeAsync(int organizationId, DocumentType documentType, int pageIndex = 1, int pageSize = 10);
        Task<Result<List<DocumentHistoryModel>>> GetOrganizationDocumentHistoryAsync(int organizationId, int documentId);
    }
}
