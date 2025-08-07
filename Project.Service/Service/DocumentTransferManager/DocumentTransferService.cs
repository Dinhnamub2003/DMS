using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.UserManager;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentTransferManager
{
    public class DocumentTransferService(IUnitOfWork unitOfWork, IUserService userService) : IDocumentTransferService
    {
        public async Task<Result<DocumentTransfer>> CreateDocumentTransferAsync(DocumentTransferAddModel documentTransfer, int createdBy)
        {
            try
            {
                var user = await unitOfWork.AppUserRepository.GetQuery(u => u.Id == createdBy).Include(u => u.Organization).FirstOrDefaultAsync();
                if (user == null)
                {
                    return Result<DocumentTransfer>.Failure("User not found");
                }
                // Check if the organization ID is valid
                if (user.Organization == null || user.Organization.Id <= 0)
                {
                    return Result<DocumentTransfer>.Failure("User does not belong to any organization");
                }
                var document = new DocumentTransfer
                {
                    CreatedBy = createdBy,
                    CreatedDate = DateTime.Now,
                    OrganizationId = documentTransfer.OrganizationId,
                    DocumentId = documentTransfer.DocumentId,
                    Status = DocumentTransferStatus.Pending,
                    UserIds = documentTransfer.UserIds
                };
                unitOfWork.DocumentTransferRepository.Add(document);
                await unitOfWork.SaveChangesAsync();
                return Result<DocumentTransfer>.Success(document);

            }
            catch (Exception ex)
            {
                return Result<DocumentTransfer>.Failure($"Error when create document transfer: {ex.Message}");
            }
        }

      

        public async Task<Result<List<DocumentTransfer>>> GetDocumentTransfersCreatedAsync(int created, int pageSize, int pageIndex)
        {
            try
            {
                var documentList = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.CreatedBy == created).ToListAsync();
                if (documentList == null)
                {
                    return Result<List<DocumentTransfer>>.Failure($"Document transfer not found");
                }
                return Result<List<DocumentTransfer>>.Success(documentList);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentTransfer>>.Failure($"Error when get list document transfer: {ex.Message}");
            }
        }
        public async Task<Result<List<DocumentTransfer>>> GetDocumentTransfersByUserAsync(int userId, int pageSize, int pageIndex)
        {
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
                return Result<List<DocumentTransfer>>.Success(documentList);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentTransfer>>.Failure($"Error when get list document transfer: {ex.Message}");
            }
        }

        public async Task<Result<DocumentTransferViewModel>> GetDocumentByDocumentTransferId(int id)
        {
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
                return Result<DocumentTransferViewModel>.Success(documentTransferViewModel);
            }
            catch (Exception ex)
            {
                return Result<DocumentTransferViewModel>.Failure($"Error when get document by document transfer id: {ex.Message}");
            }
        }

        public async Task<Result<bool>> AcceptDocumentTransfer(int documentTransferId, int created)
        {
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
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error when accepting document transfer: {ex.Message}");
            }
        }
    }
}
