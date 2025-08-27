using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Project.Model.Model.OrganizationModel.OrganizationModel;
using Microsoft.Extensions.Logging;
using Project.Service.Service.Paginiated;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentShareManager;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Project.Service.Service.OrganizationManager.Organizations
{
    public class OrganizationService(IUnitOfWork unitOfWork, ILogger<OrganizationService> logger, IDocumentShareService documentShareService, IMapper mapper) : IOrganizationService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<OrganizationService> _logger = logger;
        private readonly IDocumentShareService _documentShareService = documentShareService;
        private readonly IMapper _mapper = mapper;

        public async Task<Result<Organization>> GetCurrentOrganizationIdByUser(int userId)
        {
            try
            {
                var organization = await _unitOfWork.AppUserRepository.GetQuery()
                   .Where(u => u.Id == userId)
                   .Select(u => u.Organization)
                   .FirstOrDefaultAsync();
                if (organization == null)
                {
                    return Result<Organization>.Failure("Organization not found.");
                }

                return Result<Organization>.Success(organization);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting current organization by user ID {UserId}", userId);
                return Result<Organization>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<Result<List<Organization>>> GetOrganizationByUser(int userId, string? keyword = null)
        {
            try
            {
                var organization = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == userId)
                    .Select(u => u.Organization)
                    .ToListAsync();
                if (organization == null)
                {
                    return Result<List<Organization>>.Failure("Organization not found.");
                }
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    organization = [.. organization.Where(o => o.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))];
                }
                return Result<List<Organization>>.Success(organization);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organizations by user ID {UserId}", userId);
                return Result<List<Organization>>.Failure($"Error: {ex.Message}");
            }
        }
        public async Task<Result<int>> GetOrganizationIdByUser(int userId)
        {
            try
            {
                var organizationId = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == userId)
                    .Select(u => u.OrganizationId)
                    .FirstOrDefaultAsync();

                if (organizationId <= 0)
                {
                    return Result<int>.Failure("Organization not found.");
                }

                return Result<int>.Success((int)organizationId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization ID by user ID {UserId}", userId);
                return Result<int>.Failure($"Error: {ex.Message}");
            }
        }

        // NEW CRUD Implementations

        public async Task<Result<Organization>> CreateOrganizationAsync(OrganizationCreateModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Result<Organization>.Failure("Tên tổ chức không được để trống.");
                }

                var organization = new Organization
                {
                    Name = model.Name,
                    Description = model.Description,
                    Status = model.Status,
                    CreatedDate = DateTimeOffset.UtcNow,
                    IsDeleted = false
                };

                _unitOfWork.OrganizationRepository.Add(organization);
                await _unitOfWork.SaveChangesAsync();

                // Đã bỏ tham số thứ hai (thông báo)
                return Result<Organization>.Success(organization);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating organization.");
                return Result<Organization>.Failure($"Lỗi khi tạo tổ chức: {ex.Message}");
            }
        }

        public async Task<Result<Organization>> GetOrganizationByIdAsync(int organizationId)
        {
            try
            {
                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);
                if (organization == null || organization.IsDeleted)
                {
                    return Result<Organization>.Failure("Không tìm thấy tổ chức.");
                }
                return Result<Organization>.Success(organization);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization by ID {OrganizationId}", organizationId);
                return Result<Organization>.Failure($"Lỗi khi lấy thông tin tổ chức: {ex.Message}");
            }
        }

        public async Task<Result<PaginatedList<Organization>>> GetOrganizationsAsync(string searchTerm = null, int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                var query = _unitOfWork.OrganizationRepository.GetQuery().Where(o => !o.IsDeleted);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(o => o.Name.Contains(searchTerm) || o.Description.Contains(searchTerm));
                }

                var paginatedList = await PaginatedList<Organization>.CreateAsync(query, pageIndex, pageSize);

                return Result<PaginatedList<Organization>>.Success(paginatedList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organizations with search term '{SearchTerm}', page {PageIndex}, page size {PageSize}", searchTerm, pageIndex, pageSize);
                return Result<PaginatedList<Organization>>.Failure($"Lỗi khi lấy danh sách tổ chức: {ex.Message}");
            }
        }

        public async Task<Result<Organization>> UpdateOrganizationAsync(int organizationId, OrganizationUpdateModel model)
        {
            try
            {
                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);
                if (organization == null || organization.IsDeleted)
                {
                    return Result<Organization>.Failure("Không tìm thấy tổ chức để cập nhật.");
                }

                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Result<Organization>.Failure("Tên tổ chức không được để trống.");
                }

                organization.Name = model.Name;
                organization.Description = model.Description;
                organization.Status = model.Status;
                organization.ModifiedDate = DateTimeOffset.UtcNow; // Sử dụng ModifiedDate như trong mã của bạn

                _unitOfWork.OrganizationRepository.Update(organization);
                await _unitOfWork.SaveChangesAsync();

                // Đã bỏ tham số thứ hai (thông báo)
                return Result<Organization>.Success(organization);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating organization with ID {OrganizationId}", organizationId);
                return Result<Organization>.Failure($"Lỗi khi cập nhật tổ chức: {ex.Message}");
            }
        }

        public async Task<Result<bool>> DeleteOrganizationAsync(int organizationId)
        {
            try
            {
                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);
                if (organization == null || organization.IsDeleted)
                {
                    return Result<bool>.Failure("Không tìm thấy tổ chức để xóa.");
                }

                // Soft delete
                organization.IsDeleted = true;
                organization.DeleteAt = DateTimeOffset.UtcNow; // Sử dụng DeleteAt như trong mã của bạn

                _unitOfWork.OrganizationRepository.Update(organization); // Mark as updated
                await _unitOfWork.SaveChangesAsync();

                // Đã bỏ tham số thứ hai (thông báo)
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting organization with ID {OrganizationId}", organizationId);
                return Result<bool>.Failure($"Lỗi khi xóa tổ chức: {ex.Message}");
            }
        }

        public async Task<Result<OrganizationDocumentSummaryModel>> GetOrganizationDocumentSummaryAsync(int organizationId)
        {
            try
            {
                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);
                if (organization == null || organization.IsDeleted)
                {
                    return Result<OrganizationDocumentSummaryModel>.Failure("Không tìm thấy tổ chức.");
                }

                // Lấy tổng quan công văn
                var summary = new OrganizationDocumentSummaryModel
                {
                    OrganizationId = organizationId,
                    OrganizationName = organization.Name
                };

                // Đếm công văn theo loại
                var documents = await _unitOfWork.DocumentRepository.GetQuery()
                    .Where(d => d.OrganizationId == organizationId && !d.IsDeleted)
                    .ToListAsync();

                summary.TotalIncomingDocuments = documents.Count(d => d.Type == DocumentType.IncommingDocument);
                summary.TotalOutgoingDocuments = documents.Count(d => d.Type == DocumentType.OutgoingDocument);

                // Đếm công văn theo trạng thái chia sẻ
                var documentShares = await _unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(ds => ds.Document)
                    .Where(ds => ds.Document.OrganizationId == organizationId && !ds.IsDeleted)
                    .ToListAsync();

                summary.PendingDocuments = documentShares.Count(ds => ds.Status == DocumentShareStatus.Pending);
                summary.ProcessingDocuments = documentShares.Count(ds => ds.Status == DocumentShareStatus.Processing);
                summary.FinishedDocuments = documentShares.Count(ds => ds.Status == DocumentShareStatus.Finished);

                // Đếm chi tiết theo loại và trạng thái
                summary.PendingIncomingDocuments = documentShares.Count(ds => 
                    ds.Status == DocumentShareStatus.Pending && ds.Document.Type == DocumentType.IncommingDocument);
                summary.PendingOutgoingDocuments = documentShares.Count(ds => 
                    ds.Status == DocumentShareStatus.Pending && ds.Document.Type == DocumentType.OutgoingDocument);

                summary.ProcessingIncomingDocuments = documentShares.Count(ds => 
                    ds.Status == DocumentShareStatus.Processing && ds.Document.Type == DocumentType.IncommingDocument);
                summary.ProcessingOutgoingDocuments = documentShares.Count(ds => 
                    ds.Status == DocumentShareStatus.Processing && ds.Document.Type == DocumentType.OutgoingDocument);

                summary.FinishedIncomingDocuments = documentShares.Count(ds => 
                    ds.Status == DocumentShareStatus.Finished && ds.Document.Type == DocumentType.IncommingDocument);
                summary.FinishedOutgoingDocuments = documentShares.Count(ds => 
                    ds.Status == DocumentShareStatus.Finished && ds.Document.Type == DocumentType.OutgoingDocument);

                // Lấy công văn cần xử lý gấp
                var urgentDocuments = await _unitOfWork.DocumentRepository.GetQuery()
                    .Where(d => d.OrganizationId == organizationId && 
                               !d.IsDeleted && 
                               d.ProcessingEndDate.HasValue &&
                               d.ProcessingEndDate > DateTime.UtcNow &&
                               d.ProcessingEndDate <= DateTime.UtcNow.AddDays(7))
                    .OrderBy(d => d.ProcessingEndDate)
                    .Take(10)
                    .ToListAsync();

                foreach (var doc in urgentDocuments)
                {
                    var currentProcessor = await GetCurrentProcessorAsync(doc.Id);
                    var daysUntilDeadline = (doc.ProcessingEndDate.Value - DateTime.UtcNow).Days;

                    summary.UrgentDocuments.Add(new UrgentDocumentModel
                    {
                        DocumentId = doc.Id,
                        Summary = doc.Summary,
                        Type = (DocumentType)doc.Type,
                        Urgency = (UrgencyLevel)doc.Urgency,
                        ProcessingEndDate = doc.ProcessingEndDate,
                        CurrentProcessor = currentProcessor,
                        DaysUntilDeadline = daysUntilDeadline
                    });
                }

                // Lấy danh sách người xử lý hiện tại
                var currentProcessors = await GetCurrentProcessorsAsync(organizationId);
                summary.CurrentProcessors = currentProcessors;

                return Result<OrganizationDocumentSummaryModel>.Success(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization document summary for organization {OrganizationId}", organizationId);
                return Result<OrganizationDocumentSummaryModel>.Failure($"Lỗi khi lấy tổng quan công văn: {ex.Message}");
            }
        }

        public async Task<Result<PaginatedList<DocumentShareViewModel>>> GetOrganizationPendingDocumentsAsync(int organizationId, int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                // Lấy tất cả user trong organization
                var userIds = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.OrganizationId == organizationId && !u.IsDeleted)
                    .Select(u => u.Id)
                    .ToListAsync();

                if (!userIds.Any())
                {
                    return Result<PaginatedList<DocumentShareViewModel>>.Success(
                        new PaginatedList<DocumentShareViewModel>(new List<DocumentShareViewModel>(), 0, pageIndex, pageSize)
                    );
                }

                // Lấy tất cả documents pending trong organization
                var query = _unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(ds => ds.Document)
                    .ThenInclude(d => d.FileUploads)
                    .Include(ds => ds.Document.Category)
                    .Include(ds => ds.User)
                    .Where(ds => !ds.IsDeleted && 
                                ds.Status == DocumentShareStatus.Pending &&
                                userIds.Contains(ds.UserId));

                var projectedQuery = query
                    .OrderByDescending(x => x.CreatedDate)
                    .ProjectTo<DocumentShareViewModel>(_mapper.ConfigurationProvider);

                var paginatedResult = await PaginatedList<DocumentShareViewModel>.CreateAsync(projectedQuery, pageIndex, pageSize);
                return Result<PaginatedList<DocumentShareViewModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization pending documents for organization {OrganizationId}", organizationId);
                return Result<PaginatedList<DocumentShareViewModel>>.Failure($"Lỗi khi lấy danh sách công văn đang chờ: {ex.Message}");
            }
        }

        public async Task<Result<PaginatedList<DocumentShareViewModel>>> GetOrganizationProcessingDocumentsAsync(int organizationId, int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                // Lấy tất cả user trong organization
                var userIds = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.OrganizationId == organizationId && !u.IsDeleted)
                    .Select(u => u.Id)
                    .ToListAsync();

                if (!userIds.Any())
                {
                    return Result<PaginatedList<DocumentShareViewModel>>.Success(
                        new PaginatedList<DocumentShareViewModel>(new List<DocumentShareViewModel>(), 0, pageIndex, pageSize)
                    );
                }

                // Lấy tất cả documents processing trong organization
                var query = _unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(ds => ds.Document)
                    .ThenInclude(d => d.FileUploads)
                    .Include(ds => ds.Document.Category)
                    .Include(ds => ds.User)
                    .Where(ds => !ds.IsDeleted && 
                                ds.Status == DocumentShareStatus.Processing &&
                                userIds.Contains(ds.UserId));

                var projectedQuery = query
                    .OrderByDescending(x => x.CreatedDate)
                    .ProjectTo<DocumentShareViewModel>(_mapper.ConfigurationProvider);

                var paginatedResult = await PaginatedList<DocumentShareViewModel>.CreateAsync(projectedQuery, pageIndex, pageSize);
                return Result<PaginatedList<DocumentShareViewModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization processing documents for organization {OrganizationId}", organizationId);
                return Result<PaginatedList<DocumentShareViewModel>>.Failure($"Lỗi khi lấy danh sách công văn đang xử lý: {ex.Message}");
            }
        }

        public async Task<Result<PaginatedList<DocumentShareViewModel>>> GetOrganizationFinishedDocumentsAsync(int organizationId, int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                // Lấy tất cả user trong organization
                var userIds = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.OrganizationId == organizationId && !u.IsDeleted)
                    .Select(u => u.Id)
                    .ToListAsync();

                if (!userIds.Any())
                {
                    return Result<PaginatedList<DocumentShareViewModel>>.Success(
                        new PaginatedList<DocumentShareViewModel>(new List<DocumentShareViewModel>(), 0, pageIndex, pageSize)
                    );
                }

                // Lấy tất cả documents finished trong organization
                var query = _unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(ds => ds.Document)
                    .ThenInclude(d => d.FileUploads)
                    .Include(ds => ds.Document.Category)
                    .Include(ds => ds.User)
                    .Where(ds => !ds.IsDeleted && 
                                ds.Status == DocumentShareStatus.Finished &&
                                userIds.Contains(ds.UserId));

                var projectedQuery = query
                    .OrderByDescending(x => x.CreatedDate)
                    .ProjectTo<DocumentShareViewModel>(_mapper.ConfigurationProvider);

                var paginatedResult = await PaginatedList<DocumentShareViewModel>.CreateAsync(projectedQuery, pageIndex, pageSize);
                return Result<PaginatedList<DocumentShareViewModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization finished documents for organization {OrganizationId}", organizationId);
                return Result<PaginatedList<DocumentShareViewModel>>.Failure($"Lỗi khi lấy danh sách công văn đã hoàn thành: {ex.Message}");
            }
        }

        public async Task<Result<PaginatedList<DocumentShareViewModel>>> GetOrganizationDocumentsByTypeAsync(int organizationId, DocumentType documentType, int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                // Lấy tất cả user trong organization
                var userIds = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.OrganizationId == organizationId && !u.IsDeleted)
                    .Select(u => u.Id)
                    .ToListAsync();

                if (!userIds.Any())
                {
                    return Result<PaginatedList<DocumentShareViewModel>>.Success(
                        new PaginatedList<DocumentShareViewModel>(new List<DocumentShareViewModel>(), 0, pageIndex, pageSize)
                    );
                }

                // Lấy tất cả documents theo type trong organization
                var query = _unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(ds => ds.Document)
                    .ThenInclude(d => d.FileUploads)
                    .Include(ds => ds.Document.Category)
                    .Include(ds => ds.User)
                    .Where(ds => !ds.IsDeleted && 
                                ds.Document.Type == documentType &&
                                userIds.Contains(ds.UserId));

                var projectedQuery = query
                    .OrderByDescending(x => x.CreatedDate)
                    .ProjectTo<DocumentShareViewModel>(_mapper.ConfigurationProvider);

                var paginatedResult = await PaginatedList<DocumentShareViewModel>.CreateAsync(projectedQuery, pageIndex, pageSize);
                return Result<PaginatedList<DocumentShareViewModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization documents by type for organization {OrganizationId}, type {DocumentType}", organizationId, documentType);
                return Result<PaginatedList<DocumentShareViewModel>>.Success(
                    new PaginatedList<DocumentShareViewModel>(new List<DocumentShareViewModel>(), 0, pageIndex, pageSize)
                );
            }
        }

        public async Task<Result<List<DocumentHistoryModel>>> GetOrganizationDocumentHistoryAsync(int organizationId, int documentId)
        {
            try
            {
                // Kiểm tra document có thuộc organization không
                var document = await _unitOfWork.DocumentRepository.GetQuery()
                    .Where(d => d.Id == documentId && d.OrganizationId == organizationId && !d.IsDeleted)
                    .FirstOrDefaultAsync();

                if (document == null)
                {
                    return Result<List<DocumentHistoryModel>>.Failure("Không tìm thấy công văn trong tổ chức.");
                }

                // Lấy lịch sử từ DocumentProcess
                var documentProcesses = await _unitOfWork.DocumentProcessRepository.GetQuery()
                    .Include(dp => dp.DocumentShare)
                    .Where(dp => dp.DocumentShare.DocumentId == documentId && !dp.IsDeleted)
                    .OrderByDescending(dp => dp.CreatedDate)
                    .ToListAsync();

                var history = new List<DocumentHistoryModel>();

                foreach (var process in documentProcesses)
                {
                    var processActionText = process.Status switch
                    {
                        ProcessStatus.Accepted => "Đã trình công văn lên",
                        ProcessStatus.Rejected => "Đã trả công văn về",
                        ProcessStatus.Publish => "Đã ban hành công văn",
                        ProcessStatus.Assign => "Đã ủy quyền cho",
                        _ => "Đã xử lý"
                    };

                    history.Add(new DocumentHistoryModel
                    {
                        Status = process.DocumentShare.Status,
                        Date = process.CreatedDate.ToString("dd-MM-yyyy HH:mm:ss"),
                        Action = processActionText,
                        Request = process.Request,
                        UserName = process.UserName,
                        TargetName = process.TargetName
                    });
                }

                return Result<List<DocumentHistoryModel>>.Success(history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization document history for organization {OrganizationId}, document {DocumentId}", organizationId, documentId);
                return Result<List<DocumentHistoryModel>>.Failure($"Lỗi khi lấy lịch sử công văn: {ex.Message}");
            }
        }

        private async Task<string> GetCurrentProcessorAsync(int documentId)
        {
            try
            {
                var currentShare = await _unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(ds => ds.User)
                    .Where(ds => ds.DocumentId == documentId && 
                               ds.Status == DocumentShareStatus.Processing && 
                               !ds.IsDeleted)
                    .OrderByDescending(ds => ds.ModifiedDate)
                    .FirstOrDefaultAsync();

                return currentShare?.User?.FullName ?? "Chưa phân công";
            }
            catch
            {
                return "Chưa phân công";
            }
        }

        private async Task<List<CurrentProcessorModel>> GetCurrentProcessorsAsync(int organizationId)
        {
            try
            {
                var currentProcessors = await _unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(ds => ds.User)
                    .ThenInclude(u => u.Department)
                    .Where(ds => ds.Document.OrganizationId == organizationId && 
                               ds.Status == DocumentShareStatus.Processing && 
                               !ds.IsDeleted)
                    .GroupBy(ds => ds.UserId)
                    .Select(g => new
                    {
                        UserId = g.Key,
                        FullName = g.First().User.FullName,
                        Department = g.First().User.Department != null ? g.First().User.Department.Name : "Không xác định",
                        DocumentsInProgress = g.Count()
                    })
                    .ToListAsync();

                var result = new List<CurrentProcessorModel>();

                foreach (var processor in currentProcessors)
                {
                    // Đếm số công văn đang chờ
                    var pendingCount = await _unitOfWork.DocumentShareRepository.GetQuery()
                        .CountAsync(ds => ds.UserId == processor.UserId && 
                                        ds.Status == DocumentShareStatus.Pending && 
                                        !ds.IsDeleted);

                    result.Add(new CurrentProcessorModel
                    {
                        UserId = processor.UserId,
                        FullName = processor.FullName,
                        Department = processor.Department,
                        DocumentsInProgress = processor.DocumentsInProgress,
                        DocumentsPending = pendingCount
                    });
                }

                return result;
            }
            catch
            {
                return new List<CurrentProcessorModel>();
            }
        }
    }
}
