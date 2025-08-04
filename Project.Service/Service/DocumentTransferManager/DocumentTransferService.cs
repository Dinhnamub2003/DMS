using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentTransferManager
{
    public class DocumentTransferService(IUnitOfWork unitOfWork) : IDocumentTransferService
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
                    OrganizationId = user.Organization.Id,
                    DocumentId = documentTransfer.DocumentId,
                    Status = DocumentTransferStatus.Pending,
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

        public async Task<Result<DocumentTransfer>> GetDocumentTransferByIdAsync(int id)
        {
            try
            {
                var document = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.DocumentId == id).FirstOrDefaultAsync();
                if (document == null)
                {
                    return Result<DocumentTransfer>.Failure($"Document transfer not found");
                }
                return Result<DocumentTransfer>.Success(document);
            }
            catch (Exception ex)
            {
                return Result<DocumentTransfer>.Failure($"Error when get document transfer: {ex.Message}");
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

        public async Task<Result<Document>> GetDocumentByDocumentTransferId(int id)
        {
            try
            {
                var documentTransfer = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.Id == id)
                    .FirstOrDefaultAsync();
                if (documentTransfer == null)
                {
                    return Result<Document>.Failure("Document transfer not found");
                }
                var document = await unitOfWork.DocumentRepository.GetQuery(d => d.Id == documentTransfer.DocumentId)
                    .FirstOrDefaultAsync();
                if (document == null)
                {
                    return Result<Document>.Failure("Document not found for the given document transfer ID");
                }
                return Result<Document>.Success(document);
            }
            catch (Exception ex)
            {
                return Result<Document>.Failure($"Error when get document by document transfer id: {ex.Message}");
            }
        }

        public async Task<Result<bool>> AcceptDocumentTransfer(int documentTransferId, int created)
        {
            try
            {
                // Check if the document transfer exists
                var document = await GetDocumentByDocumentTransferId(documentTransferId);
                if (!document.IsSuccess)
                {
                    return Result<bool>.Failure(document.Error);
                }
                // Check if the document is null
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
                    CategoryId = document.Data.CategoryId,
                    DeptId = departmentId,
                    OrganizationId = organizationId,
                    Summary = document.Data.Summary,
                    Urgency = document.Data.Urgency,
                    Security = document.Data.Security,
                    Type = DocumentType.IncommingDocument,
                    SymbolNumber = document.Data.SymbolNumber,
                    Location = LocationType.Arrive,
                    ProcessingContent = document.Data.ProcessingContent,
                    ProcessingEndDate = document.Data.ProcessingEndDate
                };
                unitOfWork.DocumentRepository.Add(documentArrive);
                await unitOfWork.SaveChangesAsync();
                var documentTransfer = await unitOfWork.DocumentTransferRepository.GetByIdAsync(documentTransferId);
                if (documentTransfer == null)
                {
                    return Result<bool>.Failure("Document transfer not found");
                }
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
