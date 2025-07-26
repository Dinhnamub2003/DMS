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

                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    Status = Data.Enum.DocumentProcess.Accepted,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = created,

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

        

        public async Task<Result<bool>> ProcessDocumentAsync(int documentId, int created, Project.Data.Enum.DocumentProcess status)
        {
            try
            {
                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    Status = status,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = created,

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
                
                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    Status = Data.Enum.DocumentProcess.Rejected,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = created,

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
                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    Status = Data.Enum.DocumentProcess.SendBack,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = created,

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
