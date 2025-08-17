using AutoMapper;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Common.Helper;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.Notifications;
using Project.Service.Service.Paginiated;
using Project.Service.Service.UserManager;
using Project.Shared.Common;
using Project.Shared.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentProcessManager
{
    public class DocumentProcessService(IUnitOfWork unitOfWork, INotificationService notificationService, ILogger<DocumentProcessService> logger) : IDocumentProcessService
    {
        public async Task<Result<bool>> InsertDocumentProcess(DocumentProcessAddModel model)
        {
            logger.LogInformation("Starting to insert document process by user {CreatedBy}", model.CreatedBy);
            
            try
            {
                // Lấy thông tin người dùng từ UserNameId và TargetNameId trong 1 lần truy vấn
                var userIds = new List<int> { model.UserNameId };
                if (model.TargetNameId.HasValue)
                {
                    userIds.Add(model.TargetNameId.Value);
                }

                var users = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => userIds.Contains(u.Id))
                    .Select(u => new { u.Id, u.FullName })
                    .ToListAsync();

                var userName = users.FirstOrDefault(u => u.Id == model.UserNameId)?.FullName;
                if (string.IsNullOrEmpty(userName))
                {
                    return Result<bool>.Failure("Không tìm thấy người dùng với UserNameId");
                }

                var targetName = model.TargetNameId.HasValue 
                    ? users.FirstOrDefault(u => u.Id == model.TargetNameId.Value)?.FullName ?? null
                    : null;

                // Tạo document process mới
                var documentProcess = new DocumentProcess
                {
                    DocumentName = model.DocumentName,
                    Status = model.Status,
                    UserName = userName,
                    TargetName = targetName,
                    Request = model.Request,
                    DocumentShareId = model.DocumentShareId,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    IsDeleted = false
                };

                // Thêm vào database
                unitOfWork.DocumentProcessRepository.Add(documentProcess);
                await unitOfWork.SaveChangesAsync();

                logger.LogInformation("Successfully inserted document process {ProcessId} with UserName: {UserName}, TargetName: {TargetName}", 
                    documentProcess.Id, userName, targetName ?? "N/A");

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error inserting document process");
                return Result<bool>.Failure($"Lỗi khi thêm document process: {ex.Message}");
            }
        }

        public async Task<Result<bool>> UpdateDocumentProcess(DocumentProcessUpdateModel model)
        {
            logger.LogInformation("Starting to update document process for DocumentShareId: {DocumentShareId}", model.DocumentShareId);
            
            try
            {
                // Join với DocumentShare và where bằng DocumentShareId để lấy ra bản ghi
                var existingProcess = await unitOfWork.DocumentProcessRepository.GetQuery()
                    .Where(dp => dp.DocumentShareId == model.DocumentShareId && 
                                 !dp.IsDeleted)
                    .FirstOrDefaultAsync();

                if (existingProcess == null)
                {
                    return Result<bool>.Failure("Không tìm thấy document process để cập nhật");
                }

                var fullname = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == model.TargetNameId).Select(u => u.FullName)
                    .FirstOrDefaultAsync();

                // Cập nhật các trường
                existingProcess.Status = model.Status;
                existingProcess.TargetName = fullname;

                if (!string.IsNullOrEmpty(model.Request))
                {
                    existingProcess.Request = model.Request;
                }

                // Cập nhật thời gian sửa đổi
                existingProcess.ModifiedDate = DateTime.UtcNow;

                // Lưu thay đổi
                unitOfWork.DocumentProcessRepository.Update(existingProcess);
                await unitOfWork.SaveChangesAsync();

                logger.LogInformation("Successfully updated document process for DocumentShareId: {DocumentShareId}", model.DocumentShareId);

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating document process for DocumentShareId: {DocumentShareId}", model.DocumentShareId);
                return Result<bool>.Failure($"Lỗi khi cập nhật document process: {ex.Message}");
            }
        }
    }
}
