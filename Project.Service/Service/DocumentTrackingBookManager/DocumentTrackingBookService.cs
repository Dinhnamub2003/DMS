using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Project.Business.Infrastructure;
using Project.Common.Helper;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.CommonModel;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Model.Model.EmailModel;
using Project.Model.Model.StamModel;
using Project.Model.Model.TrackingBookModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.Email.TemplateService;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Service.Service.Notifications;
using Project.Service.Service.TrackingBookNumberManager;
using Project.Shared.Common;
using Project.Shared.Common.Enums;

namespace Project.Service.Service.DocumentTrackingBookManager
{
    public class DocumentTrackingBookService(IUnitOfWork unitOfWork, IDocumentShareService documentShareService, IDocumentProcessService documentProcessService, IEmailTemplateService emailTemplateService,
    IConfiguration configuration, IDocumentStatusManager documentStatusManager,
    IFileService fileService, ILogger<DocumentTrackingBookService> logger,
    IEncryptService encryptService, INotificationService notificationService) : IDocumentTrackingBookService
    {

        public async Task<Result<DocumentTrackingBook>> StoreDocumentGoIntoTrackingBook(DocumentTrackingBookAddModel model, int userId)
        {
            try
            {
                var document = await unitOfWork.DocumentRepository.GetQuery(d => d.Id == model.DocumentId).Include(d => d.DocumentTransfer).FirstOrDefaultAsync();
                if (document == null)
                {
                    return Result<DocumentTrackingBook>.Failure("Document not found.");
                }
                else if (document.Security == null || document.Security == 0)
                {
                    return Result<DocumentTrackingBook>.Failure("The document has not been assigned a security level.");
                }

                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
                        .Where(ds => ds.DocumentId == model.DocumentId && ds.UserId == userId && !ds.IsDeleted)
                        .OrderByDescending(ds => ds.ModifiedDate)
                        .FirstOrDefaultAsync();

                if (documentShare == null)
                {
                    return Result<DocumentTrackingBook>.Failure("Document share not found for this user.");
                }

                var trackingBook = await unitOfWork.TrackingBookRepository.GetByIdAsync(model.TrackingBookId);
                if (trackingBook == null)
                {
                    return Result<DocumentTrackingBook>.Failure("Tracking book not found.");
                }
                // Check if the document is already in the tracking book
                var documentTrackingBookExist = await unitOfWork.DocumentTrackingBookRepository.GetQuery(dtb => dtb.DocumentId == model.DocumentId && dtb.TrackingBookId == model.TrackingBookId && !dtb.IsDeleted).FirstOrDefaultAsync();
                if (documentTrackingBookExist != null)
                {
                    return Result<DocumentTrackingBook>.Failure("Document already in the tracking book.");
                }


                if (document.Status == DocumentStatus.Signed)
                {
                    var documentTrackingBook = new DocumentTrackingBook
                    {
                        DocumentId = model.DocumentId,
                        TrackingBookId = model.TrackingBookId,
                        CreatedBy = userId,
                        CreatedDate = DateTime.Now,
                        IsDeleted = false,
                        ModifiedBy = userId,
                        ModifiedDate = DateTime.Now,
                        NumberPage = model.NumberPage,
                        Signer = model.Signer,
                        ValueReferenceNumber = model.ValueRefernceNumber
                    };
                    unitOfWork.DocumentTrackingBookRepository.Add(documentTrackingBook);

                    var updateModel = new DocumentProcessUpdateModel
                    {
                        DocumentShareId = documentShare.Id,
                        Request = "Đã thêm vào sổ công văn"
                    };
                    var resultProcess = await documentProcessService.UpdateDocumentProcess(updateModel);

                    await documentStatusManager.UpdateStatusDocument(document.Id, DocumentStatus.SaveTrackingBook);
                    await unitOfWork.SaveChangesAsync();
                    return Result<DocumentTrackingBook>.Success(documentTrackingBook);
                }
                else
                {
                    return Result<DocumentTrackingBook>.Failure("Document is not signed.");
                }
            }
            catch (Exception ex)
            {
                return Result<DocumentTrackingBook>.Failure($"Failed when store document go inti tracking book {ex.Source}");
            }
        }

        public async Task<Result<bool>> UpdateDocumentTrackingBook(DocumentTrackingBookUpdateModel model)
        {
            try
            {
                var documentTrackingBook = await unitOfWork.DocumentTrackingBookRepository.GetQuery(dtb => dtb.DocumentId == model.DocumentId && !dtb.IsDeleted)
                    .FirstOrDefaultAsync();
                if (documentTrackingBook == null)
                {
                    return Result<bool>.Failure("Document tracking book not found.");
                }
                var receivers = model.Receivers ?? new List<ReceiverInfoDto>();
                documentTrackingBook.ReceiversInfor = JsonConvert.SerializeObject(receivers);
                documentTrackingBook.PublishDate = model.PublishDate;
                documentTrackingBook.ModifiedDate = DateTime.Now;
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed when update document into document tracking book {ex.Message}");
            }
        }
        public async Task<Result<int>> CountByTrackingBookIdAsync(int trackingBookId)
        {
            try
            {
                var count = await unitOfWork.DocumentTrackingBookRepository
                    .GetQuery()
                    .Where(dtb => dtb.TrackingBookId == trackingBookId && !dtb.IsDeleted)
                    .CountAsync();

                return Result<int>.Success(count);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Lỗi khi đếm DocumentTrackingBooks: {ex.Message}");
            }
        }

        public async Task<Result<bool>> StoreDocumentArriveIntoTrackingBook(string sequenceNumber, int documentId, int trackingBook, int createdBy)
        {
            try
            {
                // Gộp thành 1 truy vấn: lấy Document và DocumentTransfer cùng lúc
                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .Include(d => d.DocumentTransfer)
                    .Include(d => d.DocumentTrackingBooks)
                    .FirstOrDefaultAsync(d => d.Id == documentId);
                if (document == null)
                {
                    return Result<bool>.Failure("Document not found.");
                }

                if (document.DocumentTransfer == null)
                {
                    return Result<bool>.Failure("Document does not have associated transfer information.");
                }

                // Tạo ReceiversInfor từ dữ liệu trong DocumentTransfer
                var receiversInfo = new List<ReceiverInfoDto>();
                if (document.DocumentTransfer.OrganizationId > 0)
                {
                    var organization = await unitOfWork.OrganizationRepository.GetQuery()
                        .Where(o => o.Id == document.DocumentTransfer.OrganizationId)
                        .Select(o => new { o.Id, o.Name })
                        .FirstOrDefaultAsync();

                    if (organization != null)
                    {
                        receiversInfo.Add(new ReceiverInfoDto
                        {
                            Type = "organization",
                            OrganizationId = organization.Id,
                            OrganizationNames = organization.Name
                        });
                    }
                }
                // Chuẩn bị danh sách IDs để query tên
                var deptIds = new List<int>();
                var userIds = new List<int>();

                if (!string.IsNullOrEmpty(document.DocumentTransfer.DepartmentIds))
                {
                    deptIds = document.DocumentTransfer.DepartmentIds.Split(',')
                        .Where(id => !string.IsNullOrEmpty(id))
                        .Select(int.Parse)
                        .ToList();
                }

                if (!string.IsNullOrEmpty(document.DocumentTransfer.UserIds))
                {
                    userIds = document.DocumentTransfer.UserIds.Split(',')
                        .Where(id => !string.IsNullOrEmpty(id))
                        .Select(int.Parse)
                        .ToList();
                }

                // Query tất cả tên departments và users một lần
                var departmentNames = new Dictionary<int, string>();
                var userNames = new Dictionary<int, string>();

                if (deptIds.Any())
                {
                    var departments = await unitOfWork.DepartmentRepository.GetQuery()
                        .Where(d => deptIds.Contains(d.Id))
                        .Select(d => new { d.Id, d.Name })
                        .ToListAsync();

                    departmentNames = departments.ToDictionary(d => d.Id, d => d.Name);
                }

                if (userIds.Any())
                {
                    var users = await unitOfWork.AppUserRepository.GetQuery()
                        .Where(u => userIds.Contains(u.Id))
                        .Select(u => new { u.Id, u.FullName, u.DeptId })
                        .ToListAsync();

                    userNames = users.ToDictionary(u => u.Id, u => u.FullName);

                    // Lấy thêm department IDs của users để query tên departments
                    var userDeptIds = users.Select(u => u.DeptId).Distinct().ToList();
                    if (userDeptIds.Any())
                    {
                        var userDepartments = await unitOfWork.DepartmentRepository.GetQuery()
                            .Where(d => userDeptIds.Contains(d.Id))
                            .Select(d => new { d.Id, d.Name })
                            .ToListAsync();

                        var userDeptNames = userDepartments.ToDictionary(d => d.Id, d => d.Name);

                        // Cập nhật userNames dictionary để chứa cả user info
                        var userInfos = users.ToDictionary(u => u.Id, u => new { u.FullName, u.DeptId });

                        // Tạo receiver cho từng user với đầy đủ thông tin
                        foreach (var userId in userIds)
                        {
                            if (userInfos.TryGetValue(userId, out var userInfo))
                            {
                                receiversInfo.Add(new ReceiverInfoDto
                                {
                                    Type = "user",
                                    UserId = userId,
                                    UserNames = userNames.GetValueOrDefault(userId),
                                    DepartmentId = userInfo.DeptId,
                                    DepartmentNames = userDeptNames.GetValueOrDefault((int)userInfo.DeptId)
                                });
                            }
                        }

                        // Bỏ qua phần tạo user receivers ở dưới vì đã tạo ở đây rồi
                        userIds.Clear();
                    }
                }

                // Tạo receiver cho từng department
                foreach (var deptId in deptIds)
                {
                    receiversInfo.Add(new ReceiverInfoDto
                    {
                        Type = "department",
                        DepartmentId = deptId,
                        DepartmentNames = departmentNames.GetValueOrDefault(deptId)
                    });
                }


                // Lấy SymbolNumber theo flow: DocumentTransfer -> Document gốc -> DocumentTrackingBook
                var documentTransfer = await unitOfWork.DocumentTransferRepository.GetQuery()
                    .Where(dt => dt.Id == document.DocumentTransfer.Id)
                    .Include(dt => dt.Documents)
                    .ThenInclude(d => d.DocumentTrackingBooks)
                    .FirstOrDefaultAsync();

                // Lấy document gốc (document được gửi đi)
                var originalDocumentId = documentTransfer?.DocumentId;

                // Lấy SymbolNumber từ DocumentTrackingBook của document gốc

                int numberPage = 0;
                if (originalDocumentId.HasValue)
                {
                    var originalTrackingBook = await unitOfWork.DocumentTrackingBookRepository.GetQuery()
                        .Where(dtb => dtb.DocumentId == originalDocumentId.Value)
                        .FirstOrDefaultAsync();


                    numberPage = (int)originalTrackingBook.NumberPage;

                }


                var newDocument = new DocumentTrackingBook
                {
                    TrackingBookId = trackingBook,
                    DocumentId = documentId,
                    ArriveDate = document.DocumentTransfer.CreatedDate,
                    ReceiversInfor = JsonConvert.SerializeObject(receiversInfo),
                    CreatedBy = createdBy,
                    ModifiedBy = createdBy, // Set ModifiedBy để thỏa mãn constraint
                    CreatedDate = DateTimeOffset.UtcNow,
                    ModifiedDate = DateTimeOffset.UtcNow,
                    SymbolNumber = sequenceNumber,
                    Signer = document.DocumentTransfer.Signer,
                    NumberPage = numberPage

                };
                unitOfWork.DocumentTrackingBookRepository.Add(newDocument);

                await documentStatusManager.UpdateStatusDocument(documentId, DocumentStatus.SaveTrackingBook);
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error when saving document into tracking book: {ex.Message}");
            }
        }
        public async Task<Result<bool>> CreateDocumentArriveIntoTrackingBook(StoreDocumentArriveIntoTrackingBook model, int userId)
        {
            try
            {
                // Gộp thành 1 truy vấn: lấy Document và DocumentTransfer cùng lúc
                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .Include(d => d.DocumentTransfer)
                    .Include(d => d.DocumentTrackingBooks)
                    .FirstOrDefaultAsync(d => d.Id == model.DocumentId);
                if (document == null)
                {
                    return Result<bool>.Failure("Document not found.");
                }

                // Tạo receiversInfo từ dữ liệu trong DocumentTransferAddModel
                var receiversInfo = new List<ReceiverInfoDto>();
                
                // Xử lý organizations từ DTO
                if (model.model.OrganizationIds != null && model.model.OrganizationIds.Any())
                {
                    var orgIds = model.model.OrganizationIds.Distinct().ToList();
                    
                    // Query thông tin organization
                    var organizations = await unitOfWork.OrganizationRepository.GetQuery()
                        .Where(o => orgIds.Contains(o.Id))
                        .Select(o => new { o.Id, o.Name })
                        .ToListAsync();
                        
                    var orgNames = organizations.ToDictionary(o => o.Id, o => o.Name);
                    
                    // Tạo receiver cho từng organization
                    foreach (var orgId in orgIds)
                    {
                        receiversInfo.Add(new ReceiverInfoDto
                        {
                            Type = "organization",
                            OrganizationId = orgId,
                            OrganizationNames = orgNames.GetValueOrDefault(orgId)
                        });
                    }
                }
                // Xử lý departments từ DTO
                if (model.model.Departments != null && model.model.Departments.Any())
                {
                    var deptIds = model.model.Departments.Select(d => d.DepartmentId).Distinct().ToList();

                    // Query tên departments
                    var departments = await unitOfWork.DepartmentRepository.GetQuery()
                        .Where(d => deptIds.Contains(d.Id))
                        .Select(d => new { d.Id, d.Name })
                        .ToListAsync();

                    var departmentNames = departments.ToDictionary(d => d.Id, d => d.Name);

                    // Tạo receiver cho từng department
                    foreach (var dept in model.model.Departments)
                    {
                        receiversInfo.Add(new ReceiverInfoDto
                        {
                            Type = "department",
                            DepartmentId = dept.DepartmentId,
                            DepartmentNames = departmentNames.GetValueOrDefault(dept.DepartmentId)
                        });
                    }
                }

                // Xử lý users từ DTO
                if (model.model.Users != null && model.model.Users.Any())
                {
                    var userIds = model.model.Users.Select(u => u.UserId).Distinct().ToList();

                    // Query thông tin users và departments của họ
                    var users = await unitOfWork.AppUserRepository.GetQuery()
                        .Where(u => userIds.Contains(u.Id))
                        .Select(u => new { u.Id, u.FullName, u.DeptId })
                        .ToListAsync();

                    var userNames = users.ToDictionary(u => u.Id, u => u.FullName);

                    // Lấy department IDs của users
                    var userDeptIds = users.Where(u => u.DeptId.HasValue).Select(u => u.DeptId.Value).Distinct().ToList();

                    var userDeptNames = new Dictionary<int, string>();
                    if (userDeptIds.Any())
                    {
                        var userDepartments = await unitOfWork.DepartmentRepository.GetQuery()
                            .Where(d => userDeptIds.Contains(d.Id))
                            .Select(d => new { d.Id, d.Name })
                            .ToListAsync();

                        userDeptNames = userDepartments.ToDictionary(d => d.Id, d => d.Name);
                    }

                    // Tạo receiver cho từng user
                    foreach (var user in model.model.Users)
                    {
                        var userInfo = users.FirstOrDefault(u => u.Id == user.UserId);
                        if (userInfo != null)
                        {
                            receiversInfo.Add(new ReceiverInfoDto
                            {
                                Type = "user",
                                UserId = user.UserId,
                                UserNames = userNames.GetValueOrDefault(user.UserId),
                                DepartmentId = userInfo.DeptId,
                                DepartmentNames = userInfo.DeptId.HasValue ? userDeptNames.GetValueOrDefault(userInfo.DeptId.Value) : null
                            });
                        }
                    }
                }

                var newDocument = new DocumentTrackingBook
                {
                    TrackingBookId = model.TrackingBookId,
                    DocumentId = model.DocumentId,
                    ArriveDate = model.PublishDate,
                    ReceiversInfor = JsonConvert.SerializeObject(receiversInfo),
                    CreatedBy = userId,
                    ModifiedBy = userId,
                    CreatedDate = DateTimeOffset.UtcNow,
                    ModifiedDate = DateTimeOffset.UtcNow,
                    SymbolNumber = model.SymbolNumber,
                    ValueReferenceNumber = model.ValueReferenceNumber,
                    Signer = model.Signer,
                    NumberPage = model.NumberPage,
                    OrganizationSenderName = model.OrganizationSenderName,
                };

                unitOfWork.DocumentTrackingBookRepository.Add(newDocument);

                await documentStatusManager.UpdateStatusDocument((int)model.DocumentId, DocumentStatus.SaveTrackingBook);
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error when saving document into tracking book: {ex.Message}");
            }
        }
        /// <summary>
        /// Lấy document tracking book với thông tin chi tiết
        /// </summary>
        /// <param name="trackingBookId">ID của tracking book (null để lấy tất cả)</param>
        /// <param name="pageSize">Kích thước trang</param>
        /// <param name="pageIndex">Số trang</param>
        /// <returns>Danh sách document tracking book với thông tin chi tiết</returns>
        public async Task<Result<List<DocumentTrackingBookListViewModel>>> GetAllDocumentTrackingBooksAsync(int pageSize, int pageIndex)
        {
            try
            {
                // Xây dựng query với filter theo trackingBookId nếu có
                var query = unitOfWork.DocumentTrackingBookRepository.GetQuery(dtb => !dtb.IsDeleted);



                // Đếm tổng số bản ghi
                var totalCount = await query.CountAsync();

                // Áp dụng pagination
                var documentTrackingBooks = await query
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .Include(dtb => dtb.Document)
                        .ThenInclude(d => d.FileUploads)
                    .Include(dtb => dtb.Document)
                        .ThenInclude(d => d.Organization)
                    .Include(dtb => dtb.TrackingBook) // Include thêm thông tin tracking book
                    .OrderByDescending(dtb => dtb.CreatedDate) // Sắp xếp theo thời gian tạo mới nhất
                    .ToListAsync();

                if (documentTrackingBooks == null || !documentTrackingBooks.Any())
                {
                    return Result<List<DocumentTrackingBookListViewModel>>.Success(new List<DocumentTrackingBookListViewModel>());
                }

                // Chuyển đổi sang ViewModel
                var viewModels = new List<DocumentTrackingBookListViewModel>();
                int sequenceNumber = (pageIndex - 1) * pageSize + 1; // Tính số thứ tự

                foreach (var dtb in documentTrackingBooks)
                {
                    // Lấy file view URLs
                    var filePaths = new List<string>();
                    if (dtb.Document?.FileUploads != null)
                    {
                        foreach (var file in dtb.Document.FileUploads)
                        {
                            try
                            {
                                var fileUrlView = await fileService.GenerateFilePreviewUrlAsync(file.Id);
                                var viewUrl = fileUrlView?.Data?.ToString() ?? string.Empty;
                                if (!string.IsNullOrEmpty(viewUrl))
                                {
                                    filePaths.Add(viewUrl);
                                }
                            }
                            catch (Exception ex)
                            {
                                // Log error nhưng không dừng việc xử lý các file khác
                                logger.LogWarning("Error generating view URL for file {FileId}: {Error}", file.Id, ex.Message);
                            }
                        }
                    }

                    // Lấy thông tin user tạo công văn
                    var creator = await unitOfWork.AppUserRepository.GetByIdAsync(dtb.CreatedBy);

                    var viewModel = new DocumentTrackingBookListViewModel
                    {



                        // Trích yếu (từ Document)
                        Summary = dtb.Document?.Summary,

                        // Số ký hiệu (từ DocumentTrackingBook)
                        ValueReferenceNumber = dtb.ValueReferenceNumber,

                        // Ngày ban hành (từ DocumentTrackingBook)
                        PublishDate = dtb.PublishDate,

                        // Ngày soạn thảo (từ Document)
                        CreatedDate = dtb.Document?.CreatedDate ?? DateTimeOffset.UtcNow,

                        // Đơn vị soạn thảo (từ Document)
                        OrganizationId = dtb.Document?.OrganizationId ?? 0,
                        OrganizationName = dtb.Document?.Organization?.Name,

                        DepartmentId = dtb.Document?.DeptId ?? 0,
                        DepartmentName = dtb.Document?.Department?.Name,

                        // Files (từ Document - FileUploads)
                        FilePaths = filePaths,

                        // Thông tin bổ sung
                        DocumentId = dtb.DocumentId,
                        TrackingBookId = dtb.TrackingBookId,
                        Signer = dtb.Signer,
                        NumberPage = dtb.NumberPage,

                        // Thông tin user tạo công văn
                        CreatedBy = dtb.CreatedBy,

                    };

                    viewModels.Add(viewModel);
                }

                return Result<List<DocumentTrackingBookListViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentTrackingBookListViewModel>>.Failure($"Lỗi khi lấy danh sách document tracking book: {ex.Message}");
            }
        }

        public async Task<Result<bool>> PublishDocumentTrackingBook(int documentId, int userId)
        {
            try
            {
                var documentTrackingBook = await unitOfWork.DocumentTrackingBookRepository.GetQuery(dtb => dtb.DocumentId == documentId && !dtb.IsDeleted)
                    .Include(dtb => dtb.Document)
                        .ThenInclude(d => d.DocumentTrackingBooks)
                    .FirstOrDefaultAsync();

                var orgInfo = await unitOfWork.DocumentRepository
                    .GetQuery(d => d.Id == documentId)
                    .Join(
                        unitOfWork.DocumentTransferRepository.GetQuery(),
                        d => d.DocumentTransferId,
                        dt => dt.Id,
                        (d, dt) => new { dt.OrganizationSenderId }
                    )
                    .Join(
                        unitOfWork.OrganizationRepository.GetQuery(),
                        x => x.OrganizationSenderId,
                        o => o.Id,
                        (x, o) => new { OrganizationSenderId = o.Id, OrganizationSenderName = o.Name }
                    )
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
                int organizationSenderId = orgInfo?.OrganizationSenderId ?? 0;
                string organizationSenderName = orgInfo?.OrganizationSenderName ?? string.Empty;

                if (documentTrackingBook == null)
                {
                    return Result<bool>.Failure("Document tracking book not found.");
                }

                // Parse ReceiversInfor để lấy danh sách người nhận
                if (!string.IsNullOrEmpty(documentTrackingBook.ReceiversInfor))
                {
                    var receivers = JsonConvert.DeserializeObject<List<ReceiverInfoDto>>(documentTrackingBook.ReceiversInfor);
                    var senderUser = await unitOfWork.AppUserRepository.GetByIdAsync(userId);

                    // Tạo danh sách tất cả người nhận (bao gồm cả người trong phòng ban)
                    var allRecipients = new List<AppUser>();

                    foreach (var receiver in receivers)
                    {
                        var recipients = await GetRecipientsFromReceiverInfo(receiver);
                        allRecipients.AddRange(recipients);
                    }

                    // Loại bỏ duplicate users (nếu có người vừa được gửi trực tiếp vừa thuộc phòng ban)
                    var uniqueRecipients = allRecipients.GroupBy(u => u.Id).Select(g => g.First()).ToList();

                    // Lọc bỏ những user không có email
                    var validRecipients = uniqueRecipients.Where(u => !string.IsNullOrWhiteSpace(u.Email)).ToList();

                    logger.LogInformation("Found {TotalRecipients} total recipients, {ValidRecipients} have valid email addresses",
                        uniqueRecipients.Count, validRecipients.Count);

                    if (!validRecipients.Any())
                    {
                        logger.LogWarning("No recipients with valid email addresses found for document {DocumentId}", documentId);
                        return Result<bool>.Success(true); // Không có email nào để gửi, nhưng không phải lỗi
                    }

                    // Gửi email cho từng người nhận
                    foreach (var recipient in validRecipients)
                    {
                        var result = await SendDocumentTransferEmailAsync(senderUser, organizationSenderName, documentTrackingBook.Document, recipient);
                        if (!result.IsSuccess)
                        {
                            logger.LogError("Failed to send email to recipient {RecipientId}: {Error}", recipient.Id, result.Error);
                            // Không return failure ngay, tiếp tục gửi cho các recipient khác
                        }
                        await notificationService.CreateNotificationAsync(recipient.Id, NotificationType.DocumentPublish,
                         $"Công văn {documentTrackingBook.Document.DocumentName} đã được chia sẻ với bạn.",
                         userId,
                         documentTrackingBook.Document.Id,
                         "Document",
                          $"{configuration["App:BaseUrl"]}/incoming/pending/{documentTrackingBook.Document.Id}");
                    }

                }
                
                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Where(ds => ds.DocumentId == documentTrackingBook.DocumentId && ds.UserId == userId && !ds.IsDeleted)
                    .OrderByDescending(ds => ds.ModifiedDate)
                    .FirstOrDefaultAsync();
                if (documentShare != null)
                {
                    var _updateModel = new DocumentProcessUpdateModel
                    {
                        DocumentShareId = documentShare.Id,
                        Status = ProcessStatus.Publish
                    };
                    var resultProcess = await documentProcessService.UpdateDocumentProcess(_updateModel);
                    if (resultProcess.IsSuccess)
                    {
                        await documentShareService.FinishDocument((int)documentShare.Id);
                    }
                }
                await documentStatusManager.UpdateStatusDocument((int)documentTrackingBook.DocumentId, DocumentStatus.Published);

                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi khi xuất bản document tracking book: {ex.Message}");
            }
        }

        private async Task<List<AppUser>> GetRecipientsFromReceiverInfo(ReceiverInfoDto receiver)
        {
            try
            {
                List<AppUser> recipients = new List<AppUser>();

                switch (receiver.Type.ToLower())
                {
                    case "user":
                        // Gửi cho người dùng cụ thể
                        if (receiver.UserId.HasValue)
                        {
                            var user = await unitOfWork.AppUserRepository.GetByIdAsync(receiver.UserId.Value);
                            if (user != null && !user.IsDeleted && !string.IsNullOrWhiteSpace(user.Email))
                            {
                                recipients.Add(user);
                            }
                        }
                        break;

                    case "department":
                        // Gửi cho tất cả người trong phòng ban
                        if (receiver.DepartmentId.HasValue)
                        {
                            var departmentUsers = await unitOfWork.AppUserRepository.GetQuery(u => u.DeptId == receiver.DepartmentId.Value && !u.IsDeleted && !string.IsNullOrWhiteSpace(u.Email))
                                .ToListAsync();
                            recipients.AddRange(departmentUsers);
                        }
                        break;

                    case "organization":
                        // Gửi cho tất cả người trong tổ chức
                        if (receiver.OrganizationId.HasValue)
                        {
                            var organizationUsers = await unitOfWork.AppUserRepository.GetQuery(u => u.OrganizationId == receiver.OrganizationId.Value && !u.IsDeleted && !string.IsNullOrWhiteSpace(u.Email))
                                .ToListAsync();
                            recipients.AddRange(organizationUsers);
                        }
                        break;
                }

                return recipients;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting recipients for receiver type {Type}, ID {Id}", receiver.Type, receiver.DepartmentId ?? receiver.OrganizationId ?? receiver.UserId);
                return new List<AppUser>();
            }
        }


        private async Task<Result<bool>> SendDocumentTransferEmailAsync(AppUser senderUser, string organizationSenderName, Document documentDetails, AppUser recipient)
        {
            try
            {
                // Kiểm tra email của recipient
                if (string.IsNullOrWhiteSpace(recipient.Email))
                {
                    logger.LogWarning("Recipient {RecipientId} has no valid email address", recipient.Id);
                    return Result<bool>.Failure("Recipient has no valid email address");
                }

                // Lấy template email
                var templateDetailsResponse = await emailTemplateService.GetTemplateByKeywordAsync("DOCUMENT_TRANSFER_EMAIL");
                if (!templateDetailsResponse.IsSuccess || templateDetailsResponse.Data == null)
                {
                    logger.LogError("Failed to retrieve email template 'DOCUMENT_TRANSFER_EMAIL'. Error: {Error}", templateDetailsResponse.Message);
                    return Result<bool>.Failure("Failed to retrieve email template 'DOCUMENT_TRANSFER_EMAIL'.");
                }
                var templateDetails = templateDetailsResponse.Data;

                // Kiểm tra AvailablePlaceholders
                if (templateDetails.AvailablePlaceholders == null)
                {
                    logger.LogWarning("Template 'DOCUMENT_TRANSFER_EMAIL' has no AvailablePlaceholders defined");
                    templateDetails.AvailablePlaceholders = new List<PlaceholderInfo>();
                }

                // Lấy danh sách file để đính kèm
                var attachments = new List<AttachmentInfo>();
                var fileUploads = unitOfWork.FileUploadRepository.GetQuery(f => f.DocumentId == documentDetails.Id && !f.IsRelatedDoc).ToList();

                if (fileUploads.Any())
                {
                    foreach (var fileUpload in fileUploads)
                    {
                        try
                        {
                            // Lấy nội dung file
                            byte[] fileContent;
                            string fileName;

                            if (fileUpload.IsEncryptedFile)
                            {
                                // Nếu file đã mã hóa, giải mã trước
                                var (content, _, originalFileName) = await fileService.DownloadDecryptedFileAsync(fileUpload, (EncryptionService)encryptService);
                                fileContent = content;
                                fileName = originalFileName ?? fileUpload.EncryptedFileName;
                            }
                            else
                            {
                                // Nếu file không mã hóa, download trực tiếp
                                fileContent = await fileService.DownloadEncryptedFileAsync(fileUpload.Path);
                                fileName = fileUpload.EncryptedFileName;
                            }

                            // Thêm file vào danh sách đính kèm
                            attachments.Add(new AttachmentInfo
                            {
                                FileName = fileName,
                                Content = Convert.ToBase64String(fileContent),
                                ContentType = GetContentType(fileName)
                            });
                        }
                        catch (Exception ex)
                        {
                            logger.LogWarning("Error preparing file attachment {FileName}: {Error}", fileUpload.EncryptedFileName, ex.Message);
                        }
                    }
                }

                var additionalParams = new Dictionary<string, object>
                {
                    { "SenderName", senderUser.FullName ?? "N/A" },
                    { "SenderOrganizationName", organizationSenderName ?? "N/A" },
                    { "DocumentSummary", string.IsNullOrWhiteSpace(documentDetails.DocumentName) ? documentDetails.Summary ?? "N/A" : documentDetails.DocumentName },
                    { "DocumentSymbolNumber", documentDetails.DocumentTrackingBooks?.FirstOrDefault()?.SymbolNumber ?? "N/A" },
                    { "DocumentLink", $"{configuration["App:BaseUrl"]}" },
                    { "RecipientName", recipient.FullName ?? "N/A" },
                    { "RecipientEmail", recipient.Email }
                };

                // Tạo parameters cho email
                Dictionary<string, object> emailParameters;
                try
                {
                    emailParameters = EmailTemplateParameterBuilder.BuildParameters(
                        new { Sender = senderUser, Document = documentDetails, Recipient = recipient },
                        templateDetails.AvailablePlaceholders,
                        additionalParams
                    );
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error building email parameters for template 'DOCUMENT_TRANSFER_EMAIL'");
                    // Fallback: sử dụng trực tiếp additionalParams
                    emailParameters = additionalParams;
                }

                var emailRequest = new EmailRequestDto
                {
                    TemplateKeyword = "DOCUMENT_TRANSFER_EMAIL",
                    Parameters = emailParameters,
                    OverrideToList = recipient.Email,
                    Attachments = attachments
                };

                var emailResponse = await emailTemplateService.SendEmailAsync(emailRequest);
                if (!emailResponse.IsSuccess)
                {
                    logger.LogError("Failed to queue document transfer email for recipient {RecipientEmail}. Error: {Error}",
                        recipient.Email, emailResponse.Message);
                }
                else
                {
                    logger.LogInformation("Successfully queued document transfer email for recipient {RecipientEmail} for document {DocumentId} with {AttachmentCount} attachments",
                        recipient.Email, documentDetails.Id, attachments.Count);
                }
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error sending document transfer email to {RecipientEmail} for document {DocumentId}",
                    recipient.Email, documentDetails.Id);
                return Result<bool>.Failure($"Error sending email: {ex.Message}");
            }
        }

        // Helper method để xác định ContentType của file
        private string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".txt" => "text/plain",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
        }

        public async Task<Result<StampInfoModel>> GetStampInfoAsync(int documentId)
        {
            try
            {
                // Get document information with file uploads
                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .Include(d => d.FileUploads)
                    .Where(d => d.Id == documentId && !d.IsDeleted)
                    .FirstOrDefaultAsync();

                if (document == null)
                {
                    return Result<StampInfoModel>.Failure("Document not found.");
                }

                // Get main file (not related file) - main file has IsRelatedDoc = false
                var mainFile = document.FileUploads?.FirstOrDefault(f => !f.IsRelatedDoc);
                if (mainFile == null)
                {
                    return Result<StampInfoModel>.Failure("Main file not found for this document.");
                }

                // Get document tracking book information
                var documentTrackingBook = await unitOfWork.DocumentTrackingBookRepository.GetQuery()
                    .Where(dtb => dtb.DocumentId == documentId && !dtb.IsDeleted)
                    .Include(dtb => dtb.TrackingBook)
                    .FirstOrDefaultAsync();

                var result = new StampInfoModel
                {
                    DocumentId = documentId,
                    FileId = mainFile.Id,
                    Status = document.Status,
                    ValueReferenceNumber = documentTrackingBook?.ValueReferenceNumber
                };

                return Result<StampInfoModel>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<StampInfoModel>.Failure($"Lỗi khi lấy thông tin document tracking book: {ex.Message}");
            }
        }

        public async Task<Result<DocumentTransferDetailViewModel>> GetDocumentTrackingBookDetail(int documentId, int created)
        {
            try
            {
                var documentTrackingBook = await unitOfWork.DocumentTrackingBookRepository.GetQuery()
                    .Include(dtb => dtb.TrackingBook)
                    .Where(dtb => dtb.DocumentId == documentId)
                    .FirstOrDefaultAsync();

                if (documentTrackingBook == null)
                {
                    return Result<DocumentTransferDetailViewModel>.Failure("Document tracking book not found.");
                }

                var trackingBook = await unitOfWork.TrackingBookRepository.GetQuery()
                    .Where(tb => tb.Id == documentTrackingBook.TrackingBookId && !tb.IsDeleted)
                    .FirstOrDefaultAsync();

                if (trackingBook == null)
                {
                    return Result<DocumentTransferDetailViewModel>.Failure("Tracking book not found.");
                }
                
                var viewModel = new DocumentTransferDetailViewModel
                {
                    DocumentId = documentTrackingBook.DocumentId,
                    TrackingBookName = trackingBook.Name,
                    ValueReferenceNumber = documentTrackingBook.ValueReferenceNumber,
                    SymbolNumber = documentTrackingBook.SymbolNumber,
                    Signer = documentTrackingBook.Signer,
                    NumberPage = documentTrackingBook.NumberPage,
                    CreatedBy = documentTrackingBook.CreatedBy,
                    PublishDate = documentTrackingBook.PublishDate,
                    OrganizationSenderName = documentTrackingBook.OrganizationSenderName
                };
                // Parse ReceiversInfor và nhóm theo đơn vị/phòng ban
                if (!string.IsNullOrWhiteSpace(documentTrackingBook.ReceiversInfor))
                {
                    try
                    {
                        var receivers = JsonConvert.DeserializeObject<List<ReceiverInfoDto>>(documentTrackingBook.ReceiversInfor) ?? new List<ReceiverInfoDto>();

                        // Nhóm theo Organization trước
                        var orgGroups = receivers
                            .GroupBy(r => new { OrgId = r.OrganizationId, OrgName = r.OrganizationNames })
                            .Select(g => new ReceiverGroupViewModel
                            {
                                OrganizationId = g.Key.OrgId,
                                OrganizationNames = g.Key.OrgName,
                                // Departments trong tổ chức
                                Departments = g.Where(r => r.Type == "department" && r.DepartmentId.HasValue)
                                               .GroupBy(r => new { DeptId = r.DepartmentId!.Value, DeptName = r.DepartmentNames })
                                               .Select(dg => new DepartmentGroupViewModel
                                               {
                                                   OrganizationId = g.Key.OrgId,
                                                   OrganizationNames = g.Key.OrgName,
                                                   DepartmentId = dg.Key.DeptId,
                                                   DepartmentNames = dg.Key.DeptName,
                                                   Users = dg.SelectMany(r => receivers
                                                       .Where(u => u.Type == "user" && u.DepartmentId == dg.Key.DeptId)
                                                       .GroupBy(u => new { u.UserId, u.UserNames, u.DepartmentId, u.DepartmentNames, u.OrganizationId, u.OrganizationNames })
                                                       .Select(ug => new UserReceiverViewModel
                                                       {
                                                           UserId = ug.Key.UserId ?? 0,
                                                           UserNames = ug.Key.UserNames,
                                                           DepartmentId = ug.Key.DepartmentId,
                                                           DepartmentNames = ug.Key.DepartmentNames,
                                                           OrganizationId = ug.Key.OrganizationId,
                                                           OrganizationNames = ug.Key.OrganizationNames
                                                       }))
                                                       .ToList()
                                               })
                                               .ToList(),
                                // Users đích danh thuộc tổ chức nhưng không thuộc department được liệt kê riêng
                                Users = g.Where(r => r.Type == "user")
                                         .GroupBy(u => new { u.UserId, u.UserNames, u.DepartmentId, u.DepartmentNames, u.OrganizationId, u.OrganizationNames })
                                         .Select(ug => new UserReceiverViewModel
                                         {
                                             UserId = ug.Key.UserId ?? 0,
                                             UserNames = ug.Key.UserNames,
                                             DepartmentId = ug.Key.DepartmentId,
                                             DepartmentNames = ug.Key.DepartmentNames,
                                             OrganizationId = ug.Key.OrganizationId,
                                             OrganizationNames = ug.Key.OrganizationNames
                                         })
                                         .ToList()
                            })
                            .ToList();

                        viewModel.ReceiverGroups = orgGroups;
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "Failed to parse or group ReceiversInfor for document {DocumentId}", documentId);
                        viewModel.ReceiverGroups = new List<ReceiverGroupViewModel>();
                    }
                }
                return Result<DocumentTransferDetailViewModel>.Success(viewModel);
            }
            catch (Exception ex)
            {
                return Result<DocumentTransferDetailViewModel>.Failure($"Error when fetching data of document tracking book: {ex.Message}");
            }

        }


    }
}
