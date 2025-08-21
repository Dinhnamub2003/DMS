using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.AdministratorModel;
using Project.Model.Model.FollowerModel;
using Project.Model.Model.ReferenceTemplateModel;
using Project.Model.Model.TrackingBookCategoryModel;
using Project.Model.Model.TrackingBookModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.ReferenceTemplateManager
{
    public class ReferenceTemplateService : IReferenceTemplateService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReferenceTemplateService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public static string GetInitials(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            var words = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var initials = new StringBuilder();

            foreach (var word in words)
            {
                initials.Append(char.ToUpperInvariant(word[0]));
            }

            return initials.ToString();
        }

  

        /// <summary>
        /// Sinh mẫu số ký hiệu theo Document trong DocumentShare thay vì theo DocumentTrackingBook
        /// </summary>
        /// <param name="documentId">ID của document</param>
        /// <param name="sequenceNumber">Số thứ tự sẽ được thay thế vào [stt]</param>
        /// <param name="templateId">ID của mẫu template muốn sử dụng</param>
        /// <returns>Kết quả sinh số thứ tự</returns>
        public async Task<Result<string>> GenerateReferenceNumberByDocumentAsync(int documentId, int sequenceNumber, int templateId)
        {
            try
            {
                if (documentId <= 0)
                {
                    return Result<string>.Failure("ID document không hợp lệ.");
                }

                if (templateId <= 0)
                {
                    return Result<string>.Failure("ID template không hợp lệ.");
                }

                // Lấy thông tin document từ DocumentShare
                var document = await _unitOfWork.DocumentRepository.GetQuery()
                    .Where(d => d.Id == documentId && !d.IsDeleted)
                    .Include(d => d.Organization)
                    .Include(d => d.Category)
                    .Include(d => d.Department)
                    .FirstOrDefaultAsync();

                if (document == null)
                {
                    return Result<string>.Failure("Không tìm thấy document.");
                }

                // Lấy template theo templateId được chỉ định
                var rt = await _unitOfWork.ReferenceTemplateRepository.GetQuery()
                    .Where(r => r.Id == templateId && !r.IsDeleted)
                    .FirstOrDefaultAsync();

                if (rt == null)
                {
                    return Result<string>.Failure("Không tìm thấy mẫu template được chỉ định.");
                }

                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(document.OrganizationId);

                // Lấy categories từ document
                var categoryAcronyms = new List<string>();
                if (document.Category != null && !string.IsNullOrWhiteSpace(document.Category.Name))
                {
                    try
                    {
                        var categoryAcronym = document.Category.Name.Split(' ')
                            .Where(word => !string.IsNullOrWhiteSpace(word))
                            .Select(word => word.Substring(0, 1).ToUpper())
                            .Aggregate((current, next) => current + next);
                        categoryAcronyms.Add(categoryAcronym);
                    }
                    catch (Exception ex)
                    {
                        // Log error nếu cần
                    }
                }

                string referenceTemplate = rt.TemplateReferenceNumber;
                string valueReferenceTemplate = referenceTemplate;

                // Xử lý sinh số thứ tự theo DocumentShare
                if (referenceTemplate.Contains("[stt]"))
                {
                    // Sử dụng số thứ tự được truyền vào
                    valueReferenceTemplate = valueReferenceTemplate.Replace("[stt]", sequenceNumber.ToString());
                }

                // Xử lý các placeholder khác
                if (referenceTemplate.Contains("[hinhthucvanban]"))
                {
                    string categoryValue = string.Join("/", categoryAcronyms);
                    valueReferenceTemplate = valueReferenceTemplate.Replace("[hinhthucvanban]", categoryValue);
                }

                if (referenceTemplate.Contains("[nam]"))
                {
                    var year = DateTime.UtcNow.Year;
                    valueReferenceTemplate = valueReferenceTemplate.Replace("[nam]", year.ToString());
                }

                if (referenceTemplate.Contains("[donvi]"))
                {
                    if (organization != null && !string.IsNullOrWhiteSpace(organization.Name))
                    {
                        string orgInitials = GetInitials(organization.Name);
                        valueReferenceTemplate = valueReferenceTemplate.Replace("[donvi]", orgInitials);
                    }
                }

                // Lưu ValueReferenceNumber vào DocumentTrackingBook nếu cần
                // Hoặc có thể trả về giá trị đã sinh để client xử lý
                return Result<string>.Success(valueReferenceTemplate);
            }
            catch (ArgumentException argEx)
            {
                return Result<string>.Failure($"Tham số không hợp lệ: {argEx.Message}");
            }
            catch (InvalidOperationException invEx)
            {
                return Result<string>.Failure($"Thao tác không hợp lệ: {invEx.Message}");
            }
            catch (DbUpdateException dbEx)
            {
                return Result<string>.Failure($"Lỗi cơ sở dữ liệu: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Có lỗi xảy ra khi sinh số thứ tự: {ex.Message}");
            }
        }
    }
}

