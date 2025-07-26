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
        public async Task<Result<bool>> UpdateReferenceTemplateAsync(int trackingBookId, ReferenceTemplateUpdateModel referenceTemplateUpdate)
        {
            try
            {
                if (trackingBookId <= 0)
                {
                    return Result<bool>.Failure("ID sổ theo dõi không hợp lệ.");
                }

                if (referenceTemplateUpdate == null)
                {
                    return Result<bool>.Failure("Dữ liệu cập nhật mẫu tham chiếu không hợp lệ.");
                }

                if (string.IsNullOrWhiteSpace(referenceTemplateUpdate.TemplateReferenceNumber))
                {
                    return Result<bool>.Failure("Mẫu số tham chiếu không được để trống.");
                }

                var rt = await _unitOfWork.ReferenceTemplateRepository.GetQuery()
                    .Where(r => r.TrackingBookId == trackingBookId && !r.IsDeleted)
                    .FirstOrDefaultAsync();

                if (rt == null)
                {
                    return Result<bool>.Failure("Không tìm thấy mẫu tham chiếu cho sổ theo dõi này.");
                }

                var trackingBook = await _unitOfWork.TrackingBookRepository.GetQuery()
                    .Where(t => t.Id == trackingBookId && !t.IsDeleted)
                    .Include(t => t.TrackingBookCategories)
                    .FirstOrDefaultAsync();

                if (trackingBook == null)
                {
                    return Result<bool>.Failure("Không tìm thấy sổ theo dõi.");
                }
                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(trackingBook.OrganizationId);

                var trackingBookCategories = new List<TrackingBookCategoryViewModel>();
                var categoryAcronyms = new List<string>();

                string referenceTemplate = rt.TemplateReferenceNumber;
                string valueReferenceTemplate = referenceTemplate;

                if (trackingBookCategories != null && trackingBookCategories.Count > 0)
                {
                    foreach (var category in trackingBookCategories)
                    {
                        try
                        {
                            if (!string.IsNullOrWhiteSpace(category.CategoryName))
                            {
                                var categoryAcronym = category.CategoryName.Split(' ')
                                    .Where(word => !string.IsNullOrWhiteSpace(word))
                                    .Select(word => word.Substring(0, 1).ToUpper())
                                    .Aggregate((current, next) => current + next);
                                categoryAcronyms.Add(categoryAcronym);
                            }
                        }
                        catch (Exception ex)
                        {
                            continue;
                        }
                    }
                }
                if (referenceTemplateUpdate.NumberingType == NumberingType.NumberingByRegister)
                {
                    if (referenceTemplateUpdate.NumberingType == rt.NumberingType)
                    {
                        var no = 0;
                        if (referenceTemplate.Contains("[stt]") && rt.NumberingType != referenceTemplateUpdate.NumberingType)
                        {
                            if (referenceTemplateUpdate.NumberingType == NumberingType.NumberingByRegister)
                            {
                                var noMaxTrackingBook = await _unitOfWork.TrackingBookRepository.GetQuery()
                                    .Where(x => x.Id == trackingBookId)
                                    .OrderByDescending(x => x.CreatedDate)
                                    .Select(x => x.DisplayOrderNumber)
                                    .FirstOrDefaultAsync();
                                no = noMaxTrackingBook;
                            }
                            else
                            {
                                var categories = trackingBook.TrackingBookCategories;
                                if (categories != null)
                                {
                                    foreach (var category in categories)
                                    {
                                        var currentNumber = await _unitOfWork.TrackingBookCategoryRepository.GetQuery()
                                            .Where(x => x.CategoryId == category.CategoryId &&
                                                       x.TrackingBook.OrganizationId == trackingBook.OrganizationId)
                                            .OrderByDescending(x => x.CurrentNumber)
                                            .Select(x => x.CurrentNumber)
                                            .FirstOrDefaultAsync();

                                        if (currentNumber > no)
                                        {
                                            no = currentNumber;
                                        }
                                    }
                                }
                            }
                            valueReferenceTemplate = valueReferenceTemplate.Replace("[stt]", no.ToString());
                        }
                    }
                }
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
                rt.TemplateReferenceNumber = referenceTemplateUpdate.TemplateReferenceNumber;
                rt.ValueReferenceNumber = valueReferenceTemplate;
                rt.NumberingType = referenceTemplateUpdate.NumberingType;
                rt.ModifiedDate = DateTimeOffset.UtcNow;

                _unitOfWork.ReferenceTemplateRepository.Update(rt);

                var saveResult = await _unitOfWork.SaveChangesAsync();
                if (saveResult == 0)
                {
                    return Result<bool>.Failure("Không thể cập nhật mẫu tham chiếu vào cơ sở dữ liệu.");
                }

                return Result<bool>.Success(true);
            }
            catch (ArgumentException argEx)
            {
                return Result<bool>.Failure($"Tham số không hợp lệ: {argEx.Message}");
            }
            catch (InvalidOperationException invEx)
            {
                return Result<bool>.Failure($"Thao tác không hợp lệ: {invEx.Message}");
            }
            catch (DbUpdateException dbEx)
            {
                return Result<bool>.Failure($"Lỗi cơ sở dữ liệu khi cập nhật mẫu tham chiếu: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Có lỗi xảy ra khi cập nhật mẫu tham chiếu: {ex.Message}");
            }
        }
    }
}
