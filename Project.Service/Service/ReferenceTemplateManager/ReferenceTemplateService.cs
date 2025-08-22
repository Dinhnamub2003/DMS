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
        /// Sinh mẫu số ký hiệu theo Document và TrackingBook để chuẩn bị lưu công văn vào sổ
        /// </summary>
        /// <param name="documentId">ID của document để lấy thông tin category, organization</param>
        /// <param name="trackingBookId">ID của tracking book để lấy công thức mẫu số</param>
        /// <param name="sequenceNumber">Số thứ tự sẽ được thay thế vào [stt]</param>
        /// <returns>Kết quả sinh số thứ tự</returns>
        public async Task<Result<string>> GenerateReferenceNumberByDocumentAsync(int documentId, int trackingBookId, int sequenceNumber)
        {
            try
            {
                if (documentId <= 0)
                {
                    return Result<string>.Failure("ID document không hợp lệ.");
                }

                if (trackingBookId <= 0)
                {
                    return Result<string>.Failure("ID tracking book không hợp lệ.");
                }

                // Lấy thông tin document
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

                // Lấy thông tin tracking book
                var trackingBook = await _unitOfWork.TrackingBookRepository.GetQuery()
                    .Where(tb => tb.Id == trackingBookId && !tb.IsDeleted)
                    .FirstOrDefaultAsync();

                if (trackingBook == null)
                {
                    return Result<string>.Failure("Không tìm thấy tracking book.");
                }

                // Lấy TemplateReferenceNumber từ tracking book
                string referenceTemplate = trackingBook.TemplateReferenceNumber;
                if (string.IsNullOrWhiteSpace(referenceTemplate))
                {
                    return Result<string>.Failure("Tracking book không có template reference number.");
                }

                string valueReferenceTemplate = referenceTemplate;

                // Lấy category từ document
                string categoryValue = "";
                if (document.Category != null && !string.IsNullOrWhiteSpace(document.Category.Name))
                {
                    try
                    {
                        categoryValue = document.Category.Name.Split(' ')
                            .Where(word => !string.IsNullOrWhiteSpace(word))
                            .Select(word => word.Substring(0, 1).ToUpper())
                            .Aggregate((current, next) => current + next);
                    }
                    catch (Exception ex)
                    {
                        // Log error nếu cần
                        categoryValue = "CV"; // Giá trị mặc định nếu có lỗi
                    }
                }
                else
                {
                    categoryValue = "CV"; // Giá trị mặc định nếu không có category
                }

                var organization = document.Organization;

                // Xử lý sinh số thứ tự theo TemplateReferenceNumber từ tracking book
                if (referenceTemplate.Contains("[stt]"))
                {
                    // Sử dụng số thứ tự được truyền vào
                    valueReferenceTemplate = valueReferenceTemplate.Replace("[stt]", sequenceNumber.ToString());
                }

                // Xử lý các placeholder khác
                if (referenceTemplate.Contains("[hinhthucvanban]"))
                {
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

