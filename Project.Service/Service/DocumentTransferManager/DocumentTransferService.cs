using DocumentFormat.OpenXml.Office2010.Word;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.Notifications;
using Project.Service.Service.UserManager;
using Project.Shared.Common;
using Project.Shared.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentTransferManager
{
    public class DocumentTransferService(IUnitOfWork unitOfWork, INotificationService notificationService, ILogger<DocumentTransferService> logger, IDocumentStatusManager documentStatusManager) : IDocumentTransferService
    {
        public async Task<Result<List<DocumentTransfer>>> CreateDocumentTransferAsync(DocumentTransferAddModel documentTransfer, int createdBy)
        {
            logger.LogInformation("Starting to create document transfer for document {DocumentId} by user {CreatedBy}", documentTransfer.DocumentId, createdBy);
            try
            {
                var user = await unitOfWork.AppUserRepository.GetQuery(u => u.Id == createdBy).Include(u => u.Organization).FirstOrDefaultAsync();
                if (user == null)
                {
                    return Result<List<DocumentTransfer>>.Failure("User not found");
                }
                // Check if the organization ID is valid
                if (user.Organization == null || user.Organization.Id <= 0)
                {
                    return Result<List<DocumentTransfer>>.Failure("User does not belong to any organization");
                }
                if (documentTransfer.OrganizationIds == null || !documentTransfer.OrganizationIds.Any())
                {
                    return Result<List<DocumentTransfer>>.Failure("No organization IDs provided");
                }
                var documentTransfers = new List<DocumentTransfer>();
                foreach (var orgId in documentTransfer.OrganizationIds)
                {
        
                    var departmentIds = documentTransfer.Departments?
                        .Where(d => d.OrganizationId == orgId)
                        .Select(d => d.DepartmentId.ToString()) ?? Enumerable.Empty<string>();
                    var userIds = documentTransfer.Users?
                        .Where(u => u.OrganizationId == orgId)
                        .Select(u => u.UserId.ToString()) ?? Enumerable.Empty<string>();

                    var document = new DocumentTransfer
                    {
                        CreatedBy = createdBy,
                        CreatedDate = DateTime.Now,
                        OrganizationId = orgId,
                        DocumentId = documentTransfer.DocumentId,
                        Status = DocumentTransferStatus.Pending,
                        UserIds = userIds.Any() ? string.Join(",", userIds) : null,
                        DepartmentIds = departmentIds.Any() ? string.Join(",", departmentIds) : null,
                    };
                    unitOfWork.DocumentTransferRepository.Add(document);
                    documentTransfers.Add(document);

                    logger.LogInformation("Successfully created document transfer {TransferId} for document {DocumentId} by user {CreatedBy}", document.Id, documentTransfer.DocumentId, createdBy);
                    //Update status
                    await documentStatusManager.UpdateStatusDocument(documentTransfer.DocumentId, DocumentStatus.Published);
                    // Create notification
                    await notificationService.CreateNotificationAsync(
                        document.CreatedBy,
                        NotificationType.DocumentTransferCreate,
                        $"Đã tạo công văn chuyển giao với ID {document.Id}",
                        document.CreatedBy
                    );
                }
                await unitOfWork.SaveChangesAsync();
                return Result<List<DocumentTransfer>>.Success(documentTransfers);

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating document transfer for document {DocumentId} by user {CreatedBy}", documentTransfer.DocumentId, createdBy);
                return Result<List<DocumentTransfer>>.Failure($"Error when create document transfer: {ex.Message}");
            }
        }

      

        public async Task<Result<List<DocumentTransfer>>> GetDocumentTransfersCreatedAsync(int created, int pageSize, int pageIndex)
        {
            logger.LogInformation("Getting document transfers created by user {CreatedBy}, page {PageIndex}, size {PageSize}", created, pageIndex, pageSize);
            try
            {
                var documentList = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.CreatedBy == created).ToListAsync();
                if (documentList == null)
                {
                    return Result<List<DocumentTransfer>>.Failure($"Document transfer not found");
                }
                logger.LogInformation("Successfully retrieved {Count} document transfers created by user {CreatedBy}", documentList.Count, created);
                return Result<List<DocumentTransfer>>.Success(documentList);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document transfers created by user {CreatedBy}", created);
                return Result<List<DocumentTransfer>>.Failure($"Error when get list document transfer: {ex.Message}");
            }
        }
        public async Task<Result<List<DocumentTransfer>>> GetDocumentTransfersByUserAsync(int userId, int pageSize, int pageIndex)
        {
            logger.LogInformation("Getting document transfers for user {UserId}, page {PageIndex}, size {PageSize}", userId, pageIndex, pageSize);
            try
            {
                //Get user's organization
                var user = await unitOfWork.AppUserRepository.GetQuery(u => u.Id == userId).Include(u => u.Organization).FirstOrDefaultAsync();
                // Get organization ID
                int organizationId = user?.Organization?.Id ?? 0;
                if (organizationId <= 0)
                {
                    return Result<List<DocumentTransfer>>.Failure("User does not belong to any organization");
                }
                // Get document transfers for the organization
                var documentList = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.OrganizationId == organizationId).ToListAsync();
                if (documentList == null)
                {
                    return Result<List<DocumentTransfer>>.Failure($"Document transfer not found");
                }
                logger.LogInformation("Successfully retrieved {Count} document transfers for user {UserId}", documentList.Count, userId);
                return Result<List<DocumentTransfer>>.Success(documentList);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document transfers for user {UserId}", userId);
                return Result<List<DocumentTransfer>>.Failure($"Error when get list document transfer: {ex.Message}");
            }
        }

        public async Task<Result<DocumentTransferViewModel>> GetDocumentByDocumentTransferId(int id)
        {
            logger.LogInformation("Getting document by document transfer ID {TransferId}", id);
            try
            {
                var documentTransfer = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.Id == id)
                    .FirstOrDefaultAsync();
                if (documentTransfer == null)
                {
                    return Result<DocumentTransferViewModel>.Failure("Document transfer not found");
                }
                var document = await unitOfWork.DocumentRepository.GetQuery(d => d.Id == documentTransfer.DocumentId)
                    .FirstOrDefaultAsync();
                if (document == null)
                {
                    return Result<DocumentTransferViewModel>.Failure("Document not found for the given document transfer ID");
                }
                List<int> UserIds = documentTransfer.UserIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => int.Parse(id.Trim()))
                    .ToList();
                // Map Document to DocumentTransferViewModel
                var documentTransferViewModel = new DocumentTransferViewModel
                {
                    DoucmentId = documentTransfer.DocumentId,
                    CreatedBy = documentTransfer.CreatedBy,
                    CreatedDate = documentTransfer.CreatedDate,
                    OrganizationId = documentTransfer.OrganizationId,
                    Status = documentTransfer.Status,
                    UserIds = UserIds,
                    Document = new Document
                    {
                        Id = document.Id,
                        CategoryId = document.CategoryId,
                        Summary = document.Summary,
                        Urgency = document.Urgency,
                        Security = document.Security,
                        Type = document.Type,
                        SymbolNumber = document.SymbolNumber,
                        Location = document.Location,
                        ProcessingContent = document.ProcessingContent,
                        ProcessingEndDate = document.ProcessingEndDate
                    }
                };
                logger.LogInformation("Successfully retrieved document transfer view model for transfer ID {TransferId}", id);
                return Result<DocumentTransferViewModel>.Success(documentTransferViewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document by document transfer ID {TransferId}", id);
                return Result<DocumentTransferViewModel>.Failure($"Error when get document by document transfer id: {ex.Message}");
            }
        }

        public async Task<Result<bool>> AcceptDocumentTransfer(int documentTransferId, int created)
        {
            logger.LogInformation("Starting to accept document transfer {TransferId} by user {CreatedBy}", documentTransferId, created);
            try
            {
                // Check if the document transfer exists
                var documentTransfer = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.Id == documentTransferId).FirstOrDefaultAsync();
                if (documentTransfer == null)
                {
                    return Result<bool>.Failure("Document transfer not found");
                }
                // Check if the document is exists
                var document = await unitOfWork.DocumentRepository.GetQuery(d => d.Id == documentTransfer.DocumentId).FirstOrDefaultAsync();
                if (document == null)
                {
                    return Result<bool>.Failure("Document not found for the given document transfer ID");
                }
                // Get the user who is accepting the document transfer
                var user = await unitOfWork.AppUserRepository.GetQuery(u => u.Id == created)
                    .Include(u => u.Department)
                    .Include(u => u.Organization)
                    .FirstOrDefaultAsync();
                // Check if user exists
                if (user == null)
                {
                    return Result<bool>.Failure("User not found");
                }
                // Get user's organization and department
                var organizationId = user.Organization.Id;
                var departmentId = user.Department.Id;
                // Create a new document with the same properties as the original document
                var documentArrive = new Document
                {
                    CreatedBy = created,
                    CreatedDate = DateTime.Now,
                    CategoryId = document.CategoryId,
                    DeptId = departmentId,
                    OrganizationId = organizationId,
                    Summary = document.Summary,
                    Urgency = document.Urgency,
                    Security = document.Security,
                    Type = DocumentType.IncommingDocument,
                    SymbolNumber = document.SymbolNumber,
                    Location = LocationType.Arrive,
                    ProcessingContent = document.ProcessingContent,
                    ProcessingEndDate = document.ProcessingEndDate
                };
                unitOfWork.DocumentRepository.Add(documentArrive);  
                await unitOfWork.SaveChangesAsync();
        
                // Update the status of the document transfer to Accepted
                documentTransfer.Status = DocumentTransferStatus.Accepted;
                unitOfWork.DocumentTransferRepository.Update(documentTransfer);
                await unitOfWork.SaveChangesAsync();
                await notificationService.CreateNotificationAsync(
                    created,
                    NotificationType.DocumentTransferAccepted,
                    $"Bạn đã chấp nhận công văn chuyển giao với ID {documentTransferId}",
                    created
                );
                logger.LogInformation("Successfully accepted document transfer {TransferId} by user {CreatedBy}, created document {DocumentId}", documentTransferId, created, documentArrive.Id);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error accepting document transfer {TransferId} by user {CreatedBy}", documentTransferId, created);
                return Result<bool>.Failure($"Error when accepting document transfer: {ex.Message}");
            }
        }
    }
}
