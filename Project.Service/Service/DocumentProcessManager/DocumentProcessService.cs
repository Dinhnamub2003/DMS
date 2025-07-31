using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Common.Helper;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.Paginiated;
using Project.Service.Service.UserManager;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentProcessManager
{
    public class DocumentProcessService(IUnitOfWork unitOfWork, IUserService userService) : IDocumentProcessService
    {
        public  async Task<Result<bool>> AcceptDocument(int documentId, int created)
        {
            try
            {
                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
               .FirstOrDefaultAsync(x => x.DocumentId == documentId && x.UserId == created);

                if (documentShare == null)
                {
                    return Result<bool>.Failure("Not found document");
                }
                if(documentShare.Status != "Đang xử lý")
                {
                    return Result<bool>.Failure("Document is not in processing status");    
                }
                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    Status = Data.Enum.ProcessStatus.Accepted,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = created,
                    DocumentShareId = documentShare.Id

                };
                unitOfWork.DocumentProcessRepository.Add(document);
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }

        

        public async Task<Result<bool>> ProcessDocumentAsync(int documentId, int created, Project.Data.Enum.ProcessStatus status)
        {
            try
            {
                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
               .FirstOrDefaultAsync(x => x.DocumentId == documentId && x.UserId == created);

                if (documentShare == null)
                {
                    return Result<bool>.Failure("Not found document");
                }
                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    Status = Data.Enum.ProcessStatus.Accepted,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = created,
                    DocumentShareId = documentShare.Id

                };
                unitOfWork.DocumentProcessRepository.Add(document);
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch(Exception ex)
            {
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }

        public async Task<Result<bool>> RejectDocument(int documentId, int created)
        {
            try
            {

                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
                .FirstOrDefaultAsync(x => x.DocumentId == documentId && x.UserId == created);

                if (documentShare == null)
                {
                    return Result<bool>.Failure("Not found document");
                }
                if (documentShare.Status != "Đang xử lý")
                {
                    return Result<bool>.Failure("Document is not in processing status");
                }
                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    Status = Data.Enum.ProcessStatus.Accepted,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = created,
                    DocumentShareId = documentShare.Id

                };
                unitOfWork.DocumentProcessRepository.Add(document);
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }

        public async Task<Result<bool>> SendBackDocument(int documentId, int created)
        {
            try
            {
                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
               .FirstOrDefaultAsync(x => x.DocumentId == documentId && x.UserId == created);

                if (documentShare == null)
                {
                    return Result<bool>.Failure("Not found document");
                }
                if (documentShare.Status != "Đang xử lý")
                {
                    return Result<bool>.Failure("Document is not in processing status");
                }
                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    Status = Data.Enum.ProcessStatus.Accepted,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = created,
                    DocumentShareId = documentShare.Id

                };
                unitOfWork.DocumentProcessRepository.Add(document);
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }
    }
}
