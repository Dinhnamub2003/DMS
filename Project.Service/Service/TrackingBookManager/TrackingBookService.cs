using Project.Business.Infrastructure;
using Project.Data.Enum;
using Project.Model.Model.TrackingBookModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Common.Validation;
using Project.Data.Entity;
using DocumentFormat.OpenXml.VariantTypes;
using System.Xml.Linq;
using Project.Model.Model.TrackingBookCategoryModel;
using Project.Model.Model.AdministratorModel;
using Project.Model.Model.FollowerModel;
using DocumentFormat.OpenXml.Spreadsheet;
using ClosedXML.Excel;
using System.IO;

namespace Project.Service.Service.TrackingBookManager
{
    public class TrackingBookService : ITrackingBookService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrackingBookService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<TrackingBookViewModel>> AddOutcomingTrackingBookAsync(OutcomingTrackingBookAddModel trackingBookAdd)
        {
            try
            {
                if (trackingBookAdd == null)
                {
                    return Result<TrackingBookViewModel>.Failure("Dữ liệu đầu vào không hợp lệ.");
                }
                var dump = 0;
                if (trackingBookAdd.DisplayOrderNumber == null)
                {
                    var noMaxTrackingBook = await _unitOfWork.TrackingBookRepository.GetQuery().Where(t => t.Type == TrackingBookType.OutcomingTrackingBook && t.OrganizationId == trackingBookAdd.OrganizationId && !t.IsDeleted && t.EndDate >= DateTime.UtcNow)
                            .OrderByDescending(t => t.DisplayOrderNumber)
                            .Select(t => t.DisplayOrderNumber)
                            .FirstOrDefaultAsync();
                    dump = noMaxTrackingBook + 1;
                }
                var trackingBook = new TrackingBook
                {
                    Name = trackingBookAdd.Name,
                    Status = TrackingBookStatus.Active,
                    Type = trackingBookAdd.Type,
                    StartDate = trackingBookAdd.StartDate ?? DateTime.UtcNow,
                    EndDate = trackingBookAdd.EndDate ?? DateTime.UtcNow.AddYears(1),
                    ResetBook = trackingBookAdd.ResetBook,
                    OrganizationId = trackingBookAdd.OrganizationId ?? 0,
                    StartNumber = trackingBookAdd.StartNumber,
                    DisplayOrderNumber = (int)((trackingBookAdd.DisplayOrderNumber == null) ? dump : trackingBookAdd.DisplayOrderNumber),
                    TemplateReferenceNumber = trackingBookAdd.ReferenceTemplate?.TemplateReferenceNumber ?? "",
                    CreatedDate = DateTimeOffset.UtcNow
                };

                _unitOfWork.TrackingBookRepository.Add(trackingBook);
                var saveResult = await _unitOfWork.SaveChangesAsync();

                if (saveResult == 0 || trackingBook.Id == 0)
                {
                    return Result<TrackingBookViewModel>.Failure("Không thể lưu sổ theo dõi vào cơ sở dữ liệu.");
                }

                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(trackingBook.OrganizationId);
                var trackingBookCategories = new List<TrackingBookCategoryViewModel>();
                var administrators = new List<AdministratorViewModel>();
                var followers = new List<FollowerViewModel>();

                var trackingBookView = new TrackingBookViewModel
                {
                    Id = trackingBook.Id,
                    Name = trackingBook.Name,
                    Status = trackingBook.Status.ToString(),
                    Type = trackingBook.Type.ToString(),
                    StartNumber = trackingBook.StartNumber.ToString(),
                    DisplayOrderNumber = trackingBook.DisplayOrderNumber.ToString(),
                    StartDate = trackingBook.StartDate,
                    EndDate = trackingBook.EndDate,
                    ResetBook = trackingBook.ResetBook,
                    OrganizationId = trackingBook.OrganizationId,
                    OrganizationName = organization?.Name ?? "Chưa xác định",
                    CreatedDate = trackingBook.CreatedDate,
                    IsDeleted = false,
                    DeleteAt = null
                };

                var trackingBookId = trackingBook.Id;

                if (trackingBook.Administrators != null)
                {
                    foreach (var admin in trackingBookAdd.Administrators)
                    {
                        var administrator = new Administrator
                        {
                            UserId = admin,
                            TrackingBookId = trackingBookId,
                            CreatedDate = DateTimeOffset.UtcNow
                        };
                        _unitOfWork.AdministratorRepository.Add(administrator);
                        await _unitOfWork.SaveChangesAsync();

                        var user = await _unitOfWork.AppUserRepository.GetByIdAsync(admin);
                        if (user == null)
                        {
                            return Result<TrackingBookViewModel>.Failure($"Không tìm thấy người dùng với ID {admin}.");
                        }

                        var orgId = user.OrganizationId ?? 0;
                        var organizationTemp = await _unitOfWork.OrganizationRepository.GetQuery()
                            .FirstOrDefaultAsync(o => o.Id == orgId);
                        var depId = user.DeptId ?? 0;
                        var departmentTemp = await _unitOfWork.DepartmentRepository.GetQuery()
                            .FirstOrDefaultAsync(d => d.Id == depId);

                        var administratorView = new AdministratorViewModel
                        {
                            Id = administrator.Id,
                            Email = user.Email,
                            Avatar = user.Avatar,
                            OrganizationId = user.OrganizationId,
                            OrganizationName = organizationTemp?.Name ?? "Chưa xác định",
                            DeptId = user.DeptId,
                            DepartmentName = departmentTemp?.Name ?? "Chưa xác định",
                            RoleName = user.RoleName,
                            RoleDisplayName = user.RoleDisplayName,
                            FullName = user.FullName,
                            DisplayName = user.DisplayName
                        };
                        administrators.Add(administratorView);
                    }
                }
                trackingBookView.Administrators = administrators;

                if (trackingBook.Followers != null)
                {
                    foreach (var follower in trackingBookAdd.Followers)
                    {
                        var followerEntity = new Follower
                        {
                            UserId = follower,
                            TrackingBookId = trackingBookId,
                            CreatedDate = DateTimeOffset.UtcNow
                        };
                        _unitOfWork.FollowerRepository.Add(followerEntity);
                        await _unitOfWork.SaveChangesAsync();

                        var user = await _unitOfWork.AppUserRepository.GetByIdAsync(follower);
                        if (user == null)
                        {
                            return Result<TrackingBookViewModel>.Failure($"Không tìm thấy người dùng với ID {follower}.");
                        }

                        var orgId = user.OrganizationId ?? 0;
                        var organizationTemp = await _unitOfWork.OrganizationRepository.GetQuery()
                            .FirstOrDefaultAsync(o => o.Id == orgId);
                        var depId = user.DeptId ?? 0;
                        var departmentTemp = await _unitOfWork.DepartmentRepository.GetQuery()
                            .FirstOrDefaultAsync(d => d.Id == depId);

                        var followerView = new FollowerViewModel
                        {
                            Id = follower,
                            Email = user.Email,
                            Avatar = user.Avatar,
                            OrganizationId = user.OrganizationId,
                            OrganizationName = organizationTemp?.Name ?? "Chưa xác định",
                            DeptId = user.DeptId,
                            DepartmentName = departmentTemp?.Name ?? "Chưa xác định",
                            RoleName = user.RoleName,
                            RoleDisplayName = user.RoleDisplayName,
                            FullName = user.FullName,
                            DisplayName = user.DisplayName
                        };
                        followers.Add(followerView);
                    }
                }
                trackingBookView.Followers = followers;

                if (trackingBook.Type == TrackingBookType.OutcomingTrackingBook)
                {
                    string referenceTemplate = trackingBookAdd.ReferenceTemplate?.TemplateReferenceNumber ?? "";
                    string valueReferenceTemplate = referenceTemplate;

                    if (!string.IsNullOrWhiteSpace(referenceTemplate))
                    {
                        int no = 0;
                        var categories = trackingBookAdd.TrackingBookCategories ?? new int[0];
                        var categoryAcronyms = new List<string>();

                        for (int i = 0; i < categories.Length; i++)
                        {
                            var category = await _unitOfWork.CategoryRepository.GetQuery()
                                 .Where(x => x.Id == categories[i])
                                 .Select(x => x.Acronym)
                                 .FirstOrDefaultAsync();
                            if (category != null)
                            {
                                categoryAcronyms.Add(category);
                            }

                            var currentNumber = await _unitOfWork.TrackingBookCategoryRepository.GetQuery()
                                     .Where(x => x.CategoryId == categories[i] && x.TrackingBook.OrganizationId == trackingBook.OrganizationId)
                                     .OrderByDescending(x => x.CurrentNumber)
                                     .Select(x => x.CurrentNumber)
                                     .FirstOrDefaultAsync();

                            var trackingBookCategory = new TrackingBookCategory
                            {
                                CategoryId = categories[i],
                                TrackingBookId = trackingBookId,
                                CurrentNumber = currentNumber + 1,
                            };
                            _unitOfWork.TrackingBookCategoryRepository.Add(trackingBookCategory);
                            await _unitOfWork.SaveChangesAsync();

                            var cateTemp = await _unitOfWork.CategoryRepository.GetByIdAsync(categories[i]);
                            var trackingBookCategoryView = new TrackingBookCategoryViewModel
                            {
                                Id = trackingBookCategory.Id,
                                CategoryId = trackingBookCategory.CategoryId,
                                TrackingBookId = trackingBookCategory.TrackingBookId,
                                CurrentNumber = trackingBookCategory.CurrentNumber,
                                CategoryName = cateTemp?.Name ?? "Chưa xác định",
                                TrackingBookName = trackingBook.Name
                            };
                            trackingBookCategories.Add(trackingBookCategoryView);

                            if (currentNumber + 1 > no)
                            {
                                no = currentNumber + 1;
                            }
                        }
                        trackingBookView.TrackingBookCategories = trackingBookCategories;

                        if (referenceTemplate.Contains("[hinhthucvanban]"))
                        {
                            string categoryValue = string.Join("/", categoryAcronyms);
                            valueReferenceTemplate = valueReferenceTemplate.Replace("[hinhthucvanban]", categoryValue);
                        }
                        if (referenceTemplate.Contains("[stt]"))
                        {
                            if (trackingBookAdd.ReferenceTemplate?.NumberingType == NumberingType.NumberingByRegister)
                            {
                                var noMaxTrackingBook = await _unitOfWork.TrackingBookRepository.GetQuery().Where(t => t.Type == TrackingBookType.OutcomingTrackingBook && t.OrganizationId == trackingBook.OrganizationId && !t.IsDeleted && t.EndDate >= DateTime.UtcNow)
                                    .OrderByDescending(t => t.DisplayOrderNumber)
                                    .Select(t => t.DisplayOrderNumber)
                                    .FirstOrDefaultAsync();
                                no = noMaxTrackingBook;
                            }
                            valueReferenceTemplate = valueReferenceTemplate.Replace("[stt]", no.ToString());
                        }
                        if (referenceTemplate.Contains("[nam]"))
                        {
                            var year = DateTime.UtcNow.Year;
                            valueReferenceTemplate = valueReferenceTemplate.Replace("[nam]", year.ToString());
                        }
                        if (referenceTemplate.Contains("[donvi]"))
                        {
                            if (organization != null)
                            {
                                string orgInitials = GetInitials(organization.Name);
                                valueReferenceTemplate = valueReferenceTemplate.Replace("[donvi]", orgInitials);
                            }
                        }
                    }


                }
                else
                {
                    var categories = trackingBookAdd.TrackingBookCategories ?? new int[0];
                    for (int i = 0; i < categories.Length; i++)
                    {
                        var currentNumber = await _unitOfWork.TrackingBookCategoryRepository.GetQuery()
                                .Where(x => x.CategoryId == categories[i])
                                .OrderByDescending(x => x.CreatedDate)
                                .Select(x => x.CurrentNumber)
                                .FirstOrDefaultAsync();

                        var trackingBookCategory = new TrackingBookCategory
                        {
                            CategoryId = categories[i],
                            TrackingBookId = trackingBookId,
                            CurrentNumber = currentNumber + 1,
                        };
                        _unitOfWork.TrackingBookCategoryRepository.Add(trackingBookCategory);
                        await _unitOfWork.SaveChangesAsync();
                    }
                }

                return Result<TrackingBookViewModel>.Success(trackingBookView);
            }
            catch (DbUpdateException dbEx)
            {
                return Result<TrackingBookViewModel>.Failure($"Lỗi cơ sở dữ liệu khi thêm sổ theo dõi: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                return Result<TrackingBookViewModel>.Failure($"Có lỗi xảy ra khi thêm sổ theo dõi: {ex.Message}");
            }
        }

        public async Task<Result<TrackingBookViewModel>> AddIncomingTrackingBookAsync(IncomingTrackingBookAddModel trackingBookAdd)
        {
            try
            {
                if (trackingBookAdd == null)
                {
                    return Result<TrackingBookViewModel>.Failure("Dữ liệu đầu vào không hợp lệ.");
                }
                var dump = 0;
                if (trackingBookAdd.DisplayOrderNumber == null)
                {
                    var noMaxTrackingBook = await _unitOfWork.TrackingBookRepository.GetQuery().Where(t => t.Type == TrackingBookType.OutcomingTrackingBook && t.OrganizationId == trackingBookAdd.OrganizationId && !t.IsDeleted && t.EndDate >= DateTime.UtcNow)
                            .OrderByDescending(t => t.DisplayOrderNumber)
                            .Select(t => t.DisplayOrderNumber)
                            .FirstOrDefaultAsync();
                    dump = noMaxTrackingBook + 1;
                }
                var trackingBook = new TrackingBook
                {
                    Name = trackingBookAdd.Name,
                    Status = TrackingBookStatus.Active,
                    Type = trackingBookAdd.Type,
                    StartDate = trackingBookAdd.StartDate ?? DateTime.UtcNow,
                    EndDate = trackingBookAdd.EndDate ?? DateTime.UtcNow.AddYears(1),
                    ResetBook = trackingBookAdd.ResetBook,
                    OrganizationId = trackingBookAdd.OrganizationId ?? 0,
                    StartNumber = trackingBookAdd.StartNumber,
                    DisplayOrderNumber = (int)((trackingBookAdd.DisplayOrderNumber == null) ? dump : trackingBookAdd.DisplayOrderNumber),
                    CreatedDate = DateTimeOffset.UtcNow
                };

                _unitOfWork.TrackingBookRepository.Add(trackingBook);
                var saveResult = await _unitOfWork.SaveChangesAsync();

                if (saveResult == 0 || trackingBook.Id == 0)
                {
                    return Result<TrackingBookViewModel>.Failure("Không thể lưu sổ theo dõi vào cơ sở dữ liệu.");
                }

                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(trackingBook.OrganizationId);
                var trackingBookCategories = new List<TrackingBookCategoryViewModel>();
                var administrators = new List<AdministratorViewModel>();
                var followers = new List<FollowerViewModel>();

                var trackingBookView = new TrackingBookViewModel
                {
                    Id = trackingBook.Id,
                    Name = trackingBook.Name,
                    Status = trackingBook.Status.ToString(),
                    Type = trackingBook.Type.ToString(),
                    StartNumber = trackingBook.StartNumber.ToString(),
                    DisplayOrderNumber = trackingBook.DisplayOrderNumber.ToString(),
                    StartDate = trackingBook.StartDate,
                    EndDate = trackingBook.EndDate,
                    ResetBook = trackingBook.ResetBook,
                    OrganizationId = trackingBook.OrganizationId,
                    OrganizationName = organization?.Name ?? "Chưa xác định",
                    CreatedDate = trackingBook.CreatedDate,
                    IsDeleted = false,
                    DeleteAt = null
                };

                var trackingBookId = trackingBook.Id;

                if (trackingBook.Administrators != null)
                {
                    foreach (var admin in trackingBookAdd.Administrators)
                    {
                        var administrator = new Administrator
                        {
                            UserId = admin,
                            TrackingBookId = trackingBookId,
                            CreatedDate = DateTimeOffset.UtcNow
                        };
                        _unitOfWork.AdministratorRepository.Add(administrator);
                        await _unitOfWork.SaveChangesAsync();

                        var user = await _unitOfWork.AppUserRepository.GetByIdAsync(admin);
                        if (user == null)
                        {
                            return Result<TrackingBookViewModel>.Failure($"Không tìm thấy người dùng với ID {admin}.");
                        }

                        var orgId = user.OrganizationId ?? 0;
                        var organizationTemp = await _unitOfWork.OrganizationRepository.GetQuery()
                            .FirstOrDefaultAsync(o => o.Id == orgId);
                        var depId = user.DeptId ?? 0;
                        var departmentTemp = await _unitOfWork.DepartmentRepository.GetQuery()
                            .FirstOrDefaultAsync(d => d.Id == depId);

                        var administratorView = new AdministratorViewModel
                        {
                            Id = administrator.Id,
                            Email = user.Email,
                            Avatar = user.Avatar,
                            OrganizationId = user.OrganizationId,
                            OrganizationName = organizationTemp?.Name ?? "Chưa xác định",
                            DeptId = user.DeptId,
                            DepartmentName = departmentTemp?.Name ?? "Chưa xác định",
                            RoleName = user.RoleName,
                            RoleDisplayName = user.RoleDisplayName,
                            FullName = user.FullName,
                            DisplayName = user.DisplayName
                        };
                        administrators.Add(administratorView);
                    }
                }
                trackingBookView.Administrators = administrators;

                if (trackingBook.Followers != null)
                {
                    foreach (var follower in trackingBookAdd.Followers)
                    {
                        var followerEntity = new Follower
                        {
                            UserId = follower,
                            TrackingBookId = trackingBookId,
                            CreatedDate = DateTimeOffset.UtcNow
                        };
                        _unitOfWork.FollowerRepository.Add(followerEntity);
                        await _unitOfWork.SaveChangesAsync();

                        var user = await _unitOfWork.AppUserRepository.GetByIdAsync(follower);
                        if (user == null)
                        {
                            return Result<TrackingBookViewModel>.Failure($"Không tìm thấy người dùng với ID {follower}.");
                        }

                        var orgId = user.OrganizationId ?? 0;
                        var organizationTemp = await _unitOfWork.OrganizationRepository.GetQuery()
                            .FirstOrDefaultAsync(o => o.Id == orgId);
                        var depId = user.DeptId ?? 0;
                        var departmentTemp = await _unitOfWork.DepartmentRepository.GetQuery()
                            .FirstOrDefaultAsync(d => d.Id == depId);

                        var followerView = new FollowerViewModel
                        {
                            Id = follower,
                            Email = user.Email,
                            Avatar = user.Avatar,
                            OrganizationId = user.OrganizationId,
                            OrganizationName = organizationTemp?.Name ?? "Chưa xác định",
                            DeptId = user.DeptId,
                            DepartmentName = departmentTemp?.Name ?? "Chưa xác định",
                            RoleName = user.RoleName,
                            RoleDisplayName = user.RoleDisplayName,
                            FullName = user.FullName,
                            DisplayName = user.DisplayName
                        };
                        followers.Add(followerView);
                    }
                }
                trackingBookView.Followers = followers;

                var categories = trackingBookAdd.TrackingBookCategories ?? new int[0];
                for (int i = 0; i < categories.Length; i++)
                {
                    var currentNumber = await _unitOfWork.TrackingBookCategoryRepository.GetQuery()
                            .Where(x => x.CategoryId == categories[i])
                            .OrderByDescending(x => x.CreatedDate)
                            .Select(x => x.CurrentNumber)
                            .FirstOrDefaultAsync();

                    var trackingBookCategory = new TrackingBookCategory
                    {
                        CategoryId = categories[i],
                        TrackingBookId = trackingBookId,
                        CurrentNumber = currentNumber + 1,
                    };
                    _unitOfWork.TrackingBookCategoryRepository.Add(trackingBookCategory);
                    await _unitOfWork.SaveChangesAsync();
                }

                return Result<TrackingBookViewModel>.Success(trackingBookView);
            }
            catch (DbUpdateException dbEx)
            {
                return Result<TrackingBookViewModel>.Failure($"Lỗi cơ sở dữ liệu khi thêm sổ theo dõi: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                return Result<TrackingBookViewModel>.Failure($"Có lỗi xảy ra khi thêm sổ theo dõi: {ex.Message}");
            }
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

        public async Task<Result<bool>> AutoCompleteTrackingBookAsync(int trackingBookId)
        {
            throw new NotImplementedException();
        }

        public async Task<Result<bool>> ChangeTrackingBookStatusAsync(int trackingBookId, TrackingBookStatus status)
        {
            try
            {
                var trackingBook = await _unitOfWork.TrackingBookRepository.GetQuery()
                    .Where(t => t.Id == trackingBookId && !t.IsDeleted)
                    .FirstOrDefaultAsync();

                if (trackingBook == null)
                {
                    return Result<bool>.Failure("Không tìm thấy sổ theo dõi hoặc đã bị xóa.");
                }

                trackingBook.Status = status;
                trackingBook.ModifiedDate = DateTimeOffset.UtcNow;
                _unitOfWork.TrackingBookRepository.Update(trackingBook);

                var saveResult = await _unitOfWork.SaveChangesAsync();
                if (saveResult == 0)
                {
                    return Result<bool>.Failure("Không thể cập nhật trạng thái sổ theo dõi.");
                }

                return Result<bool>.Success(true);
            }
            catch (DbUpdateException dbEx)
            {
                return Result<bool>.Failure($"Lỗi cơ sở dữ liệu khi thay đổi trạng thái: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Có lỗi xảy ra khi thay đổi trạng thái sổ theo dõi: {ex.Message}");
            }
        }

        public async Task<Result<bool>> DeleteTrackingBookAsync(int trackingBookId)
        {
            try
            {
                var trackingBook = await _unitOfWork.TrackingBookRepository.GetQuery()
                    .Where(t => t.Id == trackingBookId && !t.IsDeleted)
                    .FirstOrDefaultAsync();

                if (trackingBook == null)
                {
                    return Result<bool>.Failure("Không tìm thấy sổ theo dõi hoặc đã bị xóa.");
                }

                trackingBook.IsDeleted = true;
                trackingBook.DeleteAt = DateTimeOffset.UtcNow;
                _unitOfWork.TrackingBookRepository.Update(trackingBook);

                var saveResult = await _unitOfWork.SaveChangesAsync();
                if (saveResult == 0)
                {
                    return Result<bool>.Failure("Không thể xóa sổ theo dõi.");
                }

                return Result<bool>.Success(true);
            }
            catch (DbUpdateException dbEx)
            {
                return Result<bool>.Failure($"Lỗi cơ sở dữ liệu khi xóa sổ theo dõi: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Có lỗi xảy ra khi xóa sổ theo dõi: {ex.Message}");
            }
        }

        public async Task<Result<List<TrackingBookListViewModel>>> GetAllTrackingBookByOrganizationIdAsync(int organizationId, TrackingBookType? trackingBookType, int[]? categories)
        {
            try
            {
                var trackingBooksQuery = _unitOfWork.TrackingBookRepository.GetQuery()
                    .Where(tb => tb.OrganizationId == organizationId && !tb.IsDeleted);

                if (trackingBookType.HasValue)
                {
                    trackingBooksQuery = trackingBooksQuery.Where(tb => tb.Type == trackingBookType.Value);
                }

                if (categories != null && categories.Length > 0)
                {
                    trackingBooksQuery = trackingBooksQuery.Where(tb =>
                        tb.TrackingBookCategories.Any(tbc => categories.Contains(tbc.CategoryId) && !tbc.IsDeleted));
                }

                var trackingBooks = await trackingBooksQuery.ToListAsync();

                if (trackingBooks == null || !trackingBooks.Any())
                {
                    return Result<List<TrackingBookListViewModel>>.Success(new List<TrackingBookListViewModel>());
                }

                var trackingBookList = new List<TrackingBookListViewModel>();
                foreach (var trackingBook in trackingBooks)
                {
                    var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(trackingBook.OrganizationId);
                    var trackingBookView = new TrackingBookListViewModel
                    {
                        Id = trackingBook.Id,
                        Name = trackingBook.Name,
                        Status = trackingBook.Status.ToString(),
                        Type = trackingBook.Type.ToString(),
                        StartDate = trackingBook.StartDate,
                        EndDate = trackingBook.EndDate,
                        ResetBook = trackingBook.ResetBook,
                        OrganizationId = trackingBook.OrganizationId,
                        OrganizationName = organization?.Name ?? "Chưa xác định",
                        CreatedDate = trackingBook.CreatedDate,
                        IsDeleted = trackingBook.IsDeleted,
                        DeleteAt = trackingBook.DeleteAt
                    };
                    if (trackingBook.Type == TrackingBookType.OutcomingTrackingBook)
                    {
                        // Sử dụng TemplateReferenceNumber trực tiếp từ TrackingBook
                        trackingBookView.TemplateReference = trackingBook.TemplateReferenceNumber;
                    }
                    else
                    {
                        trackingBookView.TemplateReference = null;
                    }
                    trackingBookList.Add(trackingBookView);
                }

                return Result<List<TrackingBookListViewModel>>.Success(trackingBookList);
            }
            catch (Exception ex)
            {
                return Result<List<TrackingBookListViewModel>>.Failure($"Có lỗi xảy ra khi lấy danh sách sổ theo dõi: {ex.Message}");
            }
        }

        public async Task<Result<TrackingBookViewModel>> GetTrackingBookByIdAsync(int trackingBookId)
        {
            try
            {
                var trackingBook = await _unitOfWork.TrackingBookRepository.GetByIdAsync(trackingBookId);
                if (trackingBook == null)
                {
                    return Result<TrackingBookViewModel>.Failure("Không tìm thấy sổ theo dõi.");
                }

                var organization = await _unitOfWork.OrganizationRepository.GetQuery()
                    .Where(o => o.Id == trackingBook.OrganizationId)
                    .FirstOrDefaultAsync();

                var administrators = await _unitOfWork.AdministratorRepository.GetQuery()
                    .Where(x => x.TrackingBookId == trackingBookId && !x.IsDeleted)
                    .ToListAsync();

                var listAdmin = new List<AdministratorViewModel>();
                foreach (var admin in administrators)
                {
                    var user = await _unitOfWork.AppUserRepository.GetByIdAsync(admin.UserId);
                    if (user == null)
                    {
                        return Result<TrackingBookViewModel>.Failure($"Không tìm thấy người dùng với ID {admin.UserId}.");
                    }

                    var orgId = user.OrganizationId ?? 0;
                    var organizationTemp = await _unitOfWork.OrganizationRepository.GetQuery()
                        .FirstOrDefaultAsync(o => o.Id == orgId);
                    var depId = user.DeptId ?? 0;
                    var departmentTemp = await _unitOfWork.DepartmentRepository.GetQuery()
                        .FirstOrDefaultAsync(d => d.Id == depId);

                    var adminView = new AdministratorViewModel
                    {
                        Id = admin.Id,
                        Email = user.Email,
                        Avatar = user.Avatar,
                        OrganizationId = user.OrganizationId,
                        OrganizationName = organizationTemp?.Name ?? "Chưa xác định",
                        DeptId = user.DeptId,
                        DepartmentName = departmentTemp?.Name ?? "Chưa xác định",
                        RoleName = user.RoleName,
                        RoleDisplayName = user.RoleDisplayName,
                        FullName = user.FullName,
                        DisplayName = user.DisplayName
                    };
                    listAdmin.Add(adminView);
                }

                var followers = await _unitOfWork.FollowerRepository.GetQuery()
                    .Where(x => x.TrackingBookId == trackingBookId && !x.IsDeleted)
                    .ToListAsync();

                var listFollower = new List<FollowerViewModel>();
                foreach (var follower in followers)
                {
                    var user = await _unitOfWork.AppUserRepository.GetByIdAsync(follower.UserId);
                    if (user == null)
                    {
                        return Result<TrackingBookViewModel>.Failure($"Không tìm thấy người dùng với ID {follower.UserId}.");
                    }

                    var orgId = user.OrganizationId ?? 0;
                    var organizationTemp = await _unitOfWork.OrganizationRepository.GetQuery()
                        .FirstOrDefaultAsync(o => o.Id == orgId);
                    var depId = user.DeptId ?? 0;
                    var departmentTemp = await _unitOfWork.DepartmentRepository.GetQuery()
                        .FirstOrDefaultAsync(d => d.Id == depId);

                    var followerView = new FollowerViewModel
                    {
                        Id = follower.Id,
                        Email = user.Email,
                        Avatar = user.Avatar,
                        OrganizationId = user.OrganizationId,
                        OrganizationName = organizationTemp?.Name ?? "Chưa xác định",
                        DeptId = user.DeptId,
                        DepartmentName = departmentTemp?.Name ?? "Chưa xác định",
                        RoleName = user.RoleName,
                        RoleDisplayName = user.RoleDisplayName,
                        FullName = user.FullName,
                        DisplayName = user.DisplayName
                    };
                    listFollower.Add(followerView);
                }

                var categories = await _unitOfWork.TrackingBookCategoryRepository.GetQuery()
                    .Where(x => x.TrackingBookId == trackingBookId && !x.IsDeleted)
                    .ToListAsync();

                var trackingBookCategories = new List<TrackingBookCategoryViewModel>();
                foreach (var category in categories)
                {
                    var cateTemp = await _unitOfWork.CategoryRepository.GetByIdAsync(category.CategoryId);
                    if (cateTemp == null)
                    {
                        return Result<TrackingBookViewModel>.Failure($"Không tìm thấy danh mục với ID {category.CategoryId}.");
                    }

                    var trackingBookCategoryView = new TrackingBookCategoryViewModel
                    {
                        Id = category.Id,
                        CategoryId = category.CategoryId,
                        TrackingBookId = category.TrackingBookId,
                        CurrentNumber = category.CurrentNumber,
                        CategoryName = cateTemp.Name,
                        TrackingBookName = trackingBook.Name
                    };
                    trackingBookCategories.Add(trackingBookCategoryView);
                }

                var trackingBookView = new TrackingBookViewModel
                {
                    Id = trackingBook.Id,
                    Name = trackingBook.Name,
                    Status = trackingBook.Status.ToString(),
                    Type = trackingBook.Type.ToString(),
                    StartNumber = trackingBook.StartNumber.ToString(),
                    DisplayOrderNumber = trackingBook.DisplayOrderNumber.ToString(),
                    StartDate = trackingBook.StartDate,
                    EndDate = trackingBook.EndDate,
                    ResetBook = trackingBook.ResetBook,
                    OrganizationId = trackingBook.OrganizationId,
                    CreatedDate = trackingBook.CreatedDate,
                    IsDeleted = trackingBook.IsDeleted,
                    DeleteAt = trackingBook.DeleteAt,
                    OrganizationName = organization?.Name ?? "Chưa xác định",
                    Administrators = listAdmin,
                    Followers = listFollower,
                    TrackingBookCategories = trackingBookCategories
                };
                if (trackingBook.Type == TrackingBookType.OutcomingTrackingBook)
                {
                    // Sử dụng TemplateReferenceNumber trực tiếp từ TrackingBook
                    trackingBookView.TemplateReference = trackingBook.TemplateReferenceNumber;
                }
                else
                {
                    trackingBookView.TemplateReference = null;
                }

                return Result<TrackingBookViewModel>.Success(trackingBookView);
            }
            catch (Exception ex)
            {
                return Result<TrackingBookViewModel>.Failure($"Có lỗi xảy ra khi lấy thông tin sổ theo dõi: {ex.Message}");
            }
        }

        public async Task<Result<bool>> UpdateTrackingBookAsync(int trackingBookId, TrackingBookUpdateModel trackingBookUpdate)
        {
            try
            {
                if (trackingBookUpdate == null)
                {
                    return Result<bool>.Failure("Dữ liệu cập nhật không hợp lệ.");
                }
                var trackingBook = await _unitOfWork.TrackingBookRepository.GetByIdAsync(trackingBookId);
                if (trackingBook == null)
                {
                    return Result<bool>.Failure("Không tìm thấy sổ theo dõi.");
                }
                trackingBook.Name = trackingBookUpdate.Name;
                trackingBook.ModifiedDate = DateTimeOffset.UtcNow;
                _unitOfWork.TrackingBookRepository.Update(trackingBook);
                await _unitOfWork.SaveChangesAsync();

                var followers = trackingBookUpdate.Followers ?? Array.Empty<int>();
                var followersCurrent = await _unitOfWork.FollowerRepository.GetQuery()
                    .Where(x => x.TrackingBookId == trackingBookId)
                    .Select(x => x.UserId)
                    .ToListAsync();
                var followersToAdd = followers.Except(followersCurrent).ToList();
                foreach (var userId in followersToAdd)
                {
                    var followerEntity = new Follower
                    {
                        UserId = userId,
                        TrackingBookId = trackingBookId,
                        CreatedDate = DateTimeOffset.UtcNow
                    };
                    _unitOfWork.FollowerRepository.Add(followerEntity);
                }
                var followersToRemove = followersCurrent.Except(followers).ToList();
                foreach (var userId in followersToRemove)
                {
                    var follower = await _unitOfWork.FollowerRepository.GetQuery()
                        .Where(x => x.TrackingBookId == trackingBookId && x.UserId == userId)
                        .FirstOrDefaultAsync();
                    if (follower != null)
                    {
                        follower.DeleteAt = DateTimeOffset.UtcNow;
                        follower.IsDeleted = true;
                        _unitOfWork.FollowerRepository.Update(follower);
                    }
                }
                var administrators = trackingBookUpdate.Administrators ?? Array.Empty<int>();
                var administratorsCurrent = await _unitOfWork.AdministratorRepository.GetQuery()
                    .Where(x => x.TrackingBookId == trackingBookId)
                    .Select(x => x.UserId)
                    .ToListAsync();
                var administratorsToAdd = administrators.Except(administratorsCurrent).ToList();
                foreach (var userId in administratorsToAdd)
                {
                    var administrator = new Administrator
                    {
                        UserId = userId,
                        TrackingBookId = trackingBookId,
                        CreatedDate = DateTimeOffset.UtcNow
                    };
                    _unitOfWork.AdministratorRepository.Add(administrator);
                }
                var administratorsToRemove = administratorsCurrent.Except(administrators).ToList();
                foreach (var userId in administratorsToRemove)
                {
                    var administrator = await _unitOfWork.AdministratorRepository.GetQuery()
                        .Where(x => x.TrackingBookId == trackingBookId && x.UserId == userId)
                        .FirstOrDefaultAsync();
                    if (administrator != null)
                    {
                        administrator.DeleteAt = DateTimeOffset.UtcNow;
                        administrator.IsDeleted = true;
                        _unitOfWork.AdministratorRepository.Update(administrator);
                    }
                }
                var finalSaveResult = await _unitOfWork.SaveChangesAsync();
                if (finalSaveResult == 0)
                {
                    return Result<bool>.Failure("Không thể cập nhật sổ theo dõi.");
                }
                return Result<bool>.Success(true);
            }
            catch (DbUpdateException dbEx)
            {
                return Result<bool>.Failure($"Lỗi cơ sở dữ liệu khi cập nhật sổ theo dõi: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Có lỗi xảy ra khi cập nhật sổ theo dõi: {ex.Message}");
            }
        }

        //public async Task<Result<bool>> StoreDocumentToTrackingBook(int trackingBookId, int documentID)
        //{
        //    try
        //    {
        //        var trackingBook = _unitOfWork.TrackingBookRepository.GetQuery()
        //            .Where(tb => tb.Id == trackingBookId && !tb.IsDeleted)
        //            .FirstOrDefault();
        //        if (trackingBook == null)
        //        {
        //            return Result<bool>.Failure("Không tìm thấy sổ theo dõi hoặc đã bị xóa.");
        //        }
        //        var document =  await _unitOfWork.DocumentRepository.GetByIdAsync(documentID);
        //        if (document == null)
        //        {
        //            return Result<bool>.Failure("Không tìm thấy tài liệu.");
        //        }
        //        document.TrackingBookId = trackingBookId;
        //        _unitOfWork.DocumentRepository.Update(document);

        //        var saveResult = _unitOfWork.SaveChangesAsync();

        //        if (saveResult.Result == 0)
        //        {
        //            return Result<bool>.Failure("Không thể lưu tài liệu vào sổ theo dõi.");
        //        }
        //        return Result<bool>.Success(true);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Result<bool>.Failure($"Có lỗi xảy ra khi lưu tài liệu vào sổ theo dõi: {ex.Message}");
        //    }
        //}

       


        public async Task<Result<bool>> StoreDocumentToTrackingBook(int trackingBookId, int documentID)
        {
            try
            {
                var trackingBook = _unitOfWork.TrackingBookRepository.GetQuery()
                    .Where(tb => tb.Id == trackingBookId && !tb.IsDeleted)
                    .FirstOrDefault();
                if (trackingBook == null)
                {
                    return Result<bool>.Failure("Không tìm thấy sổ theo dõi hoặc đã bị xóa.");
                }
                var document = await _unitOfWork.DocumentRepository.GetByIdAsync(documentID);
                if (document == null)
                {
                    return Result<bool>.Failure("Không tìm thấy tài liệu.");
                }
                
                _unitOfWork.DocumentRepository.Update(document);

                var saveResult = _unitOfWork.SaveChangesAsync();

                if (saveResult.Result == 0)
                {
                    return Result<bool>.Failure("Không thể lưu tài liệu vào sổ theo dõi.");
                }
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Có lỗi xảy ra khi lưu tài liệu vào sổ theo dõi: {ex.Message}");
            }
        }


        //public async Task<Result<bool>> StoreDocumentToTrackingBook(int trackingBookId, int documentID)
        //{
        //    try
        //    {
        //        var trackingBook = _unitOfWork.TrackingBookRepository.GetQuery()
        //            .Where(tb => tb.Id == trackingBookId && !tb.IsDeleted)
        //            .FirstOrDefault();
        //        if (trackingBook == null)
        //        {
        //            return Result<bool>.Failure("Không tìm thấy sổ theo dõi hoặc đã bị xóa.");
        //        }
        //        var document =  await _unitOfWork.DocumentRepository.GetByIdAsync(documentID);
        //        if (document == null)
        //        {
        //            return Result<bool>.Failure("Không tìm thấy tài liệu.");
        //        }
        //        document.TrackingBookId = trackingBookId;
        //        _unitOfWork.DocumentRepository.Update(document);

        //        var saveResult = _unitOfWork.SaveChangesAsync();

        //        if (saveResult.Result == 0)
        //        {
        //            return Result<bool>.Failure("Không thể lưu tài liệu vào sổ theo dõi.");
        //        }
        //        return Result<bool>.Success(true);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Result<bool>.Failure($"Có lỗi xảy ra khi lưu tài liệu vào sổ theo dõi: {ex.Message}");
        //    }
        //}

        public async Task<Result<byte[]>> ExportDocumentsToExcelAsync(int trackingBookId, int organizationId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                var trackingBook = await _unitOfWork.TrackingBookRepository.GetQuery()
                    .Where(tb => tb.Id == trackingBookId && !tb.IsDeleted)
                    .FirstOrDefaultAsync();
                if (trackingBook == null)
                {
                    return Result<byte[]>.Failure("Không tìm thấy sổ theo dõi hoặc đã bị xóa.");
                }

                // Lấy các bản ghi DocumentTrackingBook với projection để tránh lỗi JSON parsing
                var query = _unitOfWork.DocumentTrackingBookRepository.GetQuery()
                    .Where(dtb => dtb.TrackingBookId == trackingBookId
                                  && !dtb.IsDeleted
                                  && dtb.Document.OrganizationId == organizationId
                                  && dtb.PublishDate >= fromDate
                                  && dtb.PublishDate <= toDate)
                    .Select(dtb => new
                    {
                        dtb.Id,
                        dtb.DocumentId,
                        dtb.TrackingBookId,
                        dtb.ValueReferenceNumber,
                        dtb.PublishDate,
                        dtb.NumberPage,
                        dtb.Signer,
                        dtb.CreatedDate,
                        dtb.ModifiedDate,
                        // Lấy thông tin Document cơ bản
                        DocumentSummary = dtb.Document.Summary,
                        DocumentUrgency = dtb.Document.Urgency,
                        DocumentSecurity = dtb.Document.Security,
                        DocumentType = dtb.Document.Type,
                        DocumentStatus = dtb.Document.Status,
                        DocumentProcessingEndDate = dtb.Document.ProcessingEndDate,
                        DocumentProcessingContent = dtb.Document.ProcessingContent,
                        DocumentWorkflowId = dtb.Document.WorkflowId,
                        DocumentCreatedDate = dtb.Document.CreatedDate,
                        DocumentModifiedDate = dtb.Document.ModifiedDate,
                        // Lấy thông tin navigation
                        CategoryName = dtb.Document.Category.Name,
                        DepartmentName = dtb.Document.Department.Name,
                        OrganizationName = dtb.Document.Organization.Name,
                        CreatorFirstName = dtb.Document.User.FirstName,
                        CreatorLastName = dtb.Document.User.LastName,
                        CreatorEmail = dtb.Document.User.Email
                    })
                    .OrderBy(x => x.PublishDate);

                var entries = await query.ToListAsync();

                // Thu thập các documentId để lấy thông tin liên quan
                var documentIds = entries.Select(e => e.DocumentId).Distinct().ToList();

                // Lấy thông tin tổ chức hiện tại
                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);

                // Lấy tài liệu và lập từ điển phục vụ thống kê file/share
                var documents = await _unitOfWork.DocumentRepository.GetQuery()
                    .Where(d => documentIds.Contains(d.Id))
                    .Include(d => d.FileUploads)
                    .Include(d => d.DocumentShared)
                    .ToListAsync();

                var documentDict = documents.ToDictionary(d => d.Id);

                // Lấy thông tin chuyển giao mới nhất cho từng văn bản để lấy phòng ban và đơn vị nhận
                var transfers = await _unitOfWork.DocumentTransferRepository.GetQuery()
                    .Where(t => documentIds.Contains(t.DocumentId))
                    .OrderByDescending(t => t.CreatedDate)
                    .ToListAsync();

                var latestTransferByDoc = transfers
                    .GroupBy(t => t.DocumentId)
                    .ToDictionary(g => g.Key, g => g.First());

                // Tập hợp tất cả DepartmentIds cần truy vấn tên
                var allDeptIdStrings = latestTransferByDoc.Values
                    .Where(t => !string.IsNullOrWhiteSpace(t.DepartmentIds))
                    .SelectMany(t => t.DepartmentIds!.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    .Distinct()
                    .ToList();

                var deptIdInts = new List<int>();
                foreach (var s in allDeptIdStrings)
                {
                    if (int.TryParse(s, out var id)) deptIdInts.Add(id);
                }

                var departmentsDict = await _unitOfWork.DepartmentRepository.GetQuery()
                    .Where(d => deptIdInts.Contains(d.Id))
                    .ToDictionaryAsync(d => d.Id, d => d.Name);

                // Tập hợp tất cả organizationId nhận
                var receiverOrgIds = latestTransferByDoc.Values
                    .Select(t => t.OrganizationId)
                    .Distinct()
                    .ToList();

                var receiverOrgDict = await _unitOfWork.OrganizationRepository.GetQuery()
                    .Where(o => receiverOrgIds.Contains(o.Id))
                    .ToDictionaryAsync(o => o.Id, o => o.Name);

                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("TrackingBook");

                    // Title and filter info
                    var title = $"Báo cáo sổ công văn: {trackingBook.Name} ({trackingBook.Type})";
                    ws.Cell(1, 1).Value = title;
                    int totalTitleCols = 40;
                    ws.Range(1, 1, 1, totalTitleCols).Merge().Style
                        .Font.SetBold().Font.SetFontSize(16)
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    var filterInfo = $"Tổ chức: {organization?.Name ?? organizationId.ToString()} | Khoảng thời gian: {fromDate:dd/MM/yyyy} - {toDate:dd/MM/yyyy}";
                    ws.Cell(2, 1).Value = filterInfo;
                    ws.Range(2, 1, 2, totalTitleCols).Merge().Style
                        .Font.SetItalic()
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    int headerRow = 4;
                    int col = 1;
                    // Headers
                    int idxStt = col; ws.Cell(headerRow, col++).Value = "STT";
                    int idxDtbId = col; ws.Cell(headerRow, col++).Value = "DocumentTrackingBookId";
                    int idxTrackingBookId = col; ws.Cell(headerRow, col++).Value = "TrackingBookId";
                    int idxTrackingBookName = col; ws.Cell(headerRow, col++).Value = "TrackingBookName";
                    int idxDocId = col; ws.Cell(headerRow, col++).Value = "DocumentId";
                    int idxSymbol = col; ws.Cell(headerRow, col++).Value = "SymbolNumber";
                    int idxSummary = col; ws.Cell(headerRow, col++).Value = "Summary";
                    int idxCategory = col; ws.Cell(headerRow, col++).Value = "Category";
                    int idxDepartment = col; ws.Cell(headerRow, col++).Value = "Department";
                    int idxOrganization = col; ws.Cell(headerRow, col++).Value = "Organization";
                    int idxUrgency = col; ws.Cell(headerRow, col++).Value = "Urgency";
                    int idxSecurity = col; ws.Cell(headerRow, col++).Value = "Security";
                    int idxType = col; ws.Cell(headerRow, col++).Value = "Type";
                    int idxStatus = col; ws.Cell(headerRow, col++).Value = "Status";
                    int idxLocation = col; ws.Cell(headerRow, col++).Value = "Location";
                    int idxPublishDate = col; ws.Cell(headerRow, col++).Value = "PublishDate";
                    int idxSigner = col; ws.Cell(headerRow, col++).Value = "Signer";
                    int idxVersion = col; ws.Cell(headerRow, col++).Value = "Version";
                    int idxPages = col; ws.Cell(headerRow, col++).Value = "Pages";
                    int idxOrganizations = col; ws.Cell(headerRow, col++).Value = "Organizations";
                    int idxDepartments = col; ws.Cell(headerRow, col++).Value = "Departments";
                    int idxReceivers = col; ws.Cell(headerRow, col++).Value = "Receivers";
                    int idxReferenceTemplate = col; ws.Cell(headerRow, col++).Value = "ReferenceTemplate";
                    int idxDocumentCreated = col; ws.Cell(headerRow, col++).Value = "DocumentCreated";
                    int idxDocumentModified = col; ws.Cell(headerRow, col++).Value = "DocumentModified";
                    int idxProcessingEndDate = col; ws.Cell(headerRow, col++).Value = "ProcessingEndDate";
                    int idxProcessingContent = col; ws.Cell(headerRow, col++).Value = "ProcessingContent";
                    int idxWorkflowId = col; ws.Cell(headerRow, col++).Value = "WorkflowId";
                    int idxCreatorName = col; ws.Cell(headerRow, col++).Value = "CreatedBy";
                    int idxCreatorEmail = col; ws.Cell(headerRow, col++).Value = "CreatorEmail";
                    int idxFileCount = col; ws.Cell(headerRow, col++).Value = "FileCount";
                    int idxTotalFileSize = col; ws.Cell(headerRow, col++).Value = "TotalFileSizeMB";
                    int idxFileVersions = col; ws.Cell(headerRow, col++).Value = "FileVersions";
                    int idxFilePaths = col; ws.Cell(headerRow, col++).Value = "FilePaths";
                    int idxFeedbackCount = col; ws.Cell(headerRow, col++).Value = "FeedbackCount";
                    int idxProcessCount = col; ws.Cell(headerRow, col++).Value = "ProcessCount";
                    int idxHistoryCount = col; ws.Cell(headerRow, col++).Value = "HistoryCount";
                    int idxShareCount = col; ws.Cell(headerRow, col++).Value = "ShareCount";
                    int totalColumns = col - 1;

                    // Style header
                    var headerRange = ws.Range(headerRow, 1, headerRow, totalColumns);
                    headerRange.Style.Font.SetBold();
                    headerRange.Style.Fill.SetBackgroundColor(XLColor.LightGray);
                    headerRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    // Data rows
                    int dataRow = headerRow + 1;
                    int index = 1;
                    foreach (var entry in entries)
                    {
                        var docWithDetails = documentDict.GetValueOrDefault(entry.DocumentId);
                        
                        var creatorName = !string.IsNullOrEmpty(entry.CreatorFirstName) && !string.IsNullOrEmpty(entry.CreatorLastName) 
                            ? ($"{entry.CreatorFirstName} {entry.CreatorLastName}") : string.Empty;
                        var creatorEmail = entry.CreatorEmail ?? string.Empty;
                        
                        // Các trường array sẽ để trống vì đã loại bỏ khỏi query
                        string organizationsStr = "N/A";
                        string departmentsStr = "N/A";
                        string receiversStr = "N/A";
                        
                        var fileCount = docWithDetails?.FileUploads?.Count ?? 0;
                        var totalFileSizeMb = docWithDetails?.FileUploads != null ? Math.Round(docWithDetails.FileUploads.Sum(f => (double)f.FileSize) / (1024.0 * 1024.0), 2) : 0.0;
                        var fileVersions = docWithDetails?.FileUploads != null ? string.Join(", ", docWithDetails.FileUploads.Select(f => f.Version)) : string.Empty;
                        var filePaths = docWithDetails?.FileUploads != null ? string.Join("; ", docWithDetails.FileUploads.Select(f => f.Path)) : string.Empty;
                        var shareCount = docWithDetails?.DocumentShared?.Count ?? 0;

                        ws.Cell(dataRow, idxStt).Value = index++;
                        ws.Cell(dataRow, idxDtbId).Value = entry.Id;
                        ws.Cell(dataRow, idxTrackingBookId).Value = entry.TrackingBookId;
                        ws.Cell(dataRow, idxTrackingBookName).Value = trackingBook.Name ?? string.Empty;
                        ws.Cell(dataRow, idxDocId).Value = entry.DocumentId;
                        ws.Cell(dataRow, idxSummary).Value = entry.DocumentSummary ?? string.Empty;
                        ws.Cell(dataRow, idxCategory).Value = entry.CategoryName ?? string.Empty;
                        ws.Cell(dataRow, idxDepartment).Value = entry.DepartmentName ?? string.Empty;
                        ws.Cell(dataRow, idxOrganization).Value = entry.OrganizationName ?? string.Empty;
                        ws.Cell(dataRow, idxUrgency).Value = entry.DocumentUrgency.ToString();
                        ws.Cell(dataRow, idxSecurity).Value = entry.DocumentSecurity.ToString();
                        ws.Cell(dataRow, idxType).Value = entry.DocumentType.ToString();
                        ws.Cell(dataRow, idxStatus).Value = entry.DocumentStatus.ToString();
                        ws.Cell(dataRow, idxPublishDate).Value = entry.PublishDate?.LocalDateTime ?? DateTime.MinValue;
                        ws.Cell(dataRow, idxSigner).Value = entry.Signer ?? string.Empty;
                        ws.Cell(dataRow, idxPages).Value = entry.NumberPage;
                        ws.Cell(dataRow, idxOrganizations).Value = organizationsStr;
                        ws.Cell(dataRow, idxDepartments).Value = departmentsStr;
                        ws.Cell(dataRow, idxReceivers).Value = receiversStr;
                        ws.Cell(dataRow, idxDocumentCreated).Value = entry.DocumentCreatedDate.LocalDateTime;
                        ws.Cell(dataRow, idxDocumentModified).Value = entry.DocumentModifiedDate.LocalDateTime;
                        ws.Cell(dataRow, idxProcessingEndDate).Value = entry.DocumentProcessingEndDate;
                        ws.Cell(dataRow, idxProcessingContent).Value = entry.DocumentProcessingContent ?? string.Empty;
                        ws.Cell(dataRow, idxWorkflowId).Value = entry.DocumentWorkflowId;
                        ws.Cell(dataRow, idxCreatorName).Value = creatorName;
                        ws.Cell(dataRow, idxCreatorEmail).Value = creatorEmail;
                        ws.Cell(dataRow, idxFileCount).Value = fileCount;
                        ws.Cell(dataRow, idxTotalFileSize).Value = totalFileSizeMb;
                        ws.Cell(dataRow, idxFileVersions).Value = fileVersions;
                        ws.Cell(dataRow, idxFilePaths).Value = filePaths;
                        ws.Cell(dataRow, idxShareCount).Value = shareCount;
                        dataRow++;
                    }

                    // Formats
                    ws.Column(idxPublishDate).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                    ws.Column(idxDocumentCreated).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                    ws.Column(idxDocumentModified).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                    ws.Column(idxProcessingEndDate).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                    ws.Column(idxTotalFileSize).Style.NumberFormat.Format = "0.00";

                    // Wrap text for long columns
                    ws.Column(idxSummary).Style.Alignment.WrapText = true;
                    ws.Column(idxOrganizations).Style.Alignment.WrapText = true;
                    ws.Column(idxDepartments).Style.Alignment.WrapText = true;
                    ws.Column(idxReceivers).Style.Alignment.WrapText = true;
                    ws.Column(idxProcessingContent).Style.Alignment.WrapText = true;
                    ws.Column(idxFilePaths).Style.Alignment.WrapText = true;

                    // Auto filter and freeze panes
                    ws.Range(headerRow, 1, dataRow - 1, totalColumns).SetAutoFilter();
                    ws.SheetView.FreezeRows(headerRow);

                    // Borders for data
                    var dataRange = ws.Range(headerRow, 1, dataRow - 1, totalColumns);
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    ws.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        var bytes = stream.ToArray();
                        return Result<byte[]>.Success(bytes);
                    }
                }
            }
            catch (Exception ex)
            {
                return Result<byte[]>.Failure($"Có lỗi xảy ra khi xuất Excel: {ex.Message}");
            }
        }

        public async Task<Result<byte[]>> ExportOutcomingDocumentsToExcelAsync(int trackingBookId, int organizationId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                var trackingBook = await _unitOfWork.TrackingBookRepository.GetQuery()
                    .Where(tb => tb.Id == trackingBookId && !tb.IsDeleted && tb.Type == TrackingBookType.OutcomingTrackingBook)
                    .FirstOrDefaultAsync();
                if (trackingBook == null)
                {
                    return Result<byte[]>.Failure("Không tìm thấy sổ công văn đi hoặc đã bị xóa.");
                }

                var query = _unitOfWork.DocumentTrackingBookRepository.GetQuery()
                    .Where(dtb => dtb.TrackingBookId == trackingBookId
                                  && !dtb.IsDeleted
                                  && dtb.Document.OrganizationId == organizationId
                                  && dtb.PublishDate >= fromDate
                                  && dtb.PublishDate <= toDate)
                    .Select(dtb => new
                    {
                        dtb.Id,
                        dtb.DocumentId,
                        dtb.SymbolNumber,
                        dtb.ValueReferenceNumber,
                        dtb.TrackingBookId,
                        dtb.PublishDate,
                        dtb.Signer,
                        dtb.CreatedDate,
                        // Document info
                        DocumentSummary = dtb.Document.Summary,
                        DocumentUrgency = dtb.Document.Urgency,
                        DocumentSecurity = dtb.Document.Security,
                        CategoryName = dtb.Document.Category.Name,
                        CreatorFirstName = dtb.Document.User.FirstName,
                        CreatorLastName = dtb.Document.User.LastName
                    })
                    .OrderBy(x => x.PublishDate);

                var entries = await query.ToListAsync();

                // Lấy transfer mới nhất theo DocumentId
                var documentIds = entries.Select(e => e.DocumentId).Distinct().ToList();
                var transfers = await _unitOfWork.DocumentTransferRepository.GetQuery()
                    .Where(t => documentIds.Contains(t.DocumentId))
                    .OrderByDescending(t => t.CreatedDate)
                    .ToListAsync();

                var latestTransferByDoc = transfers
                    .GroupBy(t => t.DocumentId)
                    .ToDictionary(g => g.Key, g => g.First());

                // Chuẩn bị tra cứu người nhận và phòng ban nhận
                var deptIdSet = new HashSet<int>();
                var userIdSet = new HashSet<int>();
                foreach (var t in latestTransferByDoc.Values)
                {
                    if (!string.IsNullOrWhiteSpace(t.DepartmentIds))
                    {
                        foreach (var s in t.DepartmentIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                        {
                            if (int.TryParse(s, out var id)) deptIdSet.Add(id);
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(t.UserIds))
                    {
                        foreach (var s in t.UserIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                        {
                            if (int.TryParse(s, out var id)) userIdSet.Add(id);
                        }
                    }
                }

                // Fetch names for receivers
                var departments = await _unitOfWork.DepartmentRepository.GetQuery()
                    .Where(d => deptIdSet.Contains(d.Id))
                    .Select(d => new { d.Id, d.Name })
                    .ToListAsync();
                var deptDict = departments.ToDictionary(d => d.Id, d => d.Name);

                var users = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => userIdSet.Contains(u.Id))
                    .Select(u => new { u.Id, u.FullName })
                    .ToListAsync();
                var userDict = users.ToDictionary(u => u.Id, u => u.FullName ?? string.Empty);

                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);

                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("SoCongVanDi");

                    var title = $"SỔ CÔNG VĂN ĐI: {trackingBook.Name}";
                    ws.Cell(1, 1).Value = title;
                    int totalTitleCols = 15;
                    ws.Range(1, 1, 1, totalTitleCols).Merge().Style
                        .Font.SetBold().Font.SetFontSize(16)
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    var filterInfo = $"Tổ chức: {organization?.Name ?? organizationId.ToString()} | Khoảng thời gian: {fromDate:dd/MM/yyyy} - {toDate:dd/MM/yyyy}";
                    ws.Cell(2, 1).Value = filterInfo;
                    ws.Range(2, 1, 2, totalTitleCols).Merge().Style
                        .Font.SetItalic()
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    int headerRow = 4;
                    int col = 1;
                    // Headers (exact order requested)
                    int idxStt = col; ws.Cell(headerRow, col++).Value = "STT";
                    int idxDocId = col; ws.Cell(headerRow, col++).Value = "DocumentId";
                    int idxSymbol = col; ws.Cell(headerRow, col++).Value = "Số kí hiệu";
                    int idxSummary = col; ws.Cell(headerRow, col++).Value = "Trích yếu";
                    int idxCategory = col; ws.Cell(headerRow, col++).Value = "Thể loại";
                    int idxUrgency = col; ws.Cell(headerRow, col++).Value = "Độ khẩn";
                    int idxSecurity = col; ws.Cell(headerRow, col++).Value = "Bảo mật";
                    int idxForm = col; ws.Cell(headerRow, col++).Value = "Hình thức";
                    int idxPublishDate = col; ws.Cell(headerRow, col++).Value = "Ngày ban hành";
                    int idxSigner = col; ws.Cell(headerRow, col++).Value = "Người ký";
                    int idxCreatorName = col; ws.Cell(headerRow, col++).Value = "Người vào sổ";
                    int idxCreatedDate = col; ws.Cell(headerRow, col++).Value = "Ngày vào sổ";
                    int idxReceivers = col; ws.Cell(headerRow, col++).Value = "Người nhận";
                    int idxDepartments = col; ws.Cell(headerRow, col++).Value = "Phòng ban nhận";
                    int idxOrgReceiver = col; ws.Cell(headerRow, col++).Value = "Đơn vị nhận";

                    int totalColumns = col - 1;

                    var headerRange = ws.Range(headerRow, 1, headerRow, totalColumns);
                    headerRange.Style.Font.SetBold();
                    headerRange.Style.Fill.SetBackgroundColor(XLColor.LightGray);
                    headerRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    int dataRow = headerRow + 1;
                    int index = 1;
                    foreach (var entry in entries)
                    {
                        // Người vào sổ
                        var creatorName = (!string.IsNullOrEmpty(entry.CreatorFirstName) || !string.IsNullOrEmpty(entry.CreatorLastName))
                            ? ($"{entry.CreatorFirstName} {entry.CreatorLastName}").Trim()
                            : string.Empty;

                        // Receiver info (transfer mới nhất)
                        latestTransferByDoc.TryGetValue(entry.DocumentId, out var transfer);
                        string receiversStr = string.Empty;
                        string departmentsStr = string.Empty;
                        string receiverOrgName = string.Empty;
                        string formValue = "Ngoại Tuyến"; // default external

                        if (transfer != null)
                        {
                            // Người nhận
                            if (!string.IsNullOrWhiteSpace(transfer.UserIds))
                            {
                                var names = new List<string>();
                                foreach (var s in transfer.UserIds.Split(',', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (int.TryParse(s, out var id) && userDict.TryGetValue(id, out var fullName))
                                    {
                                        names.Add(fullName);
                                    }
                                }
                                receiversStr = string.Join("; ", names);
                            }

                            // Phòng ban nhận
                            if (!string.IsNullOrWhiteSpace(transfer.DepartmentIds))
                            {
                                var names = new List<string>();
                                foreach (var s in transfer.DepartmentIds.Split(',', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (int.TryParse(s, out var id) && deptDict.TryGetValue(id, out var dname))
                                    {
                                        names.Add(dname);
                                    }
                                }
                                departmentsStr = string.Join("; ", names);
                            }

                            // Đơn vị nhận
                            var recvOrg = await _unitOfWork.OrganizationRepository.GetByIdAsync(transfer.OrganizationId);
                            receiverOrgName = recvOrg?.Name ?? string.Empty;

                            // Hình thức: Nội bộ nếu tổ chức nhận == tổ chức hiện tại, ngược lại Ngoại Tuyến
                            formValue = (transfer.OrganizationId == organizationId) ? "Nội bộ" : "Ngoại Tuyến";
                        }
                        else
                        {
                            receiversStr = string.Empty;
                            departmentsStr = string.Empty;
                            receiverOrgName = string.Empty;
                            formValue = "Ngoại Tuyến";
                        }

                        ws.Cell(dataRow, idxStt).Value = index++;
                        ws.Cell(dataRow, idxDocId).Value = entry.DocumentId;
                        ws.Cell(dataRow, idxSymbol).Value = entry.ValueReferenceNumber ?? string.Empty;
                        ws.Cell(dataRow, idxSummary).Value = entry.DocumentSummary ?? string.Empty;
                        ws.Cell(dataRow, idxCategory).Value = entry.CategoryName ?? string.Empty;
                        ws.Cell(dataRow, idxUrgency).Value = entry.DocumentUrgency.ToString();
                        ws.Cell(dataRow, idxSecurity).Value = entry.DocumentSecurity.ToString();
                        ws.Cell(dataRow, idxForm).Value = formValue;
                        ws.Cell(dataRow, idxPublishDate).Value = entry.PublishDate?.LocalDateTime ?? DateTime.MinValue;
                        ws.Cell(dataRow, idxSigner).Value = entry.Signer ?? string.Empty;
                        ws.Cell(dataRow, idxCreatorName).Value = creatorName;
                        ws.Cell(dataRow, idxCreatedDate).Value = entry.CreatedDate.LocalDateTime;
                        ws.Cell(dataRow, idxReceivers).Value = receiversStr;
                        ws.Cell(dataRow, idxDepartments).Value = departmentsStr;
                        ws.Cell(dataRow, idxOrgReceiver).Value = receiverOrgName;
                        dataRow++;
                    }

                    ws.Column(idxPublishDate).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                    ws.Column(idxCreatedDate).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";

                    ws.Column(idxSummary).Style.Alignment.WrapText = true;
                    ws.Column(idxReceivers).Style.Alignment.WrapText = true;
                    ws.Column(idxDepartments).Style.Alignment.WrapText = true;

                    ws.Range(headerRow, 1, dataRow - 1, totalColumns).SetAutoFilter();
                    ws.SheetView.FreezeRows(headerRow);

                    var dataRange = ws.Range(headerRow, 1, dataRow - 1, totalColumns);
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    ws.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        var bytes = stream.ToArray();
                        return Result<byte[]>.Success(bytes);
                    }
                }
            }
            catch (Exception ex)
            {
                return Result<byte[]>.Failure($"Có lỗi xảy ra khi xuất Excel sổ công văn đi: {ex.Message}");
            }
        }

        public async Task<Result<byte[]>> ExportIncomingDocumentsToExcelAsync(int trackingBookId, int organizationId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                var trackingBook = await _unitOfWork.TrackingBookRepository.GetQuery()
                    .Where(tb => tb.Id == trackingBookId && !tb.IsDeleted && tb.Type == TrackingBookType.IncomingTrackingBook)
                    .FirstOrDefaultAsync();
                if (trackingBook == null)
                {
                    return Result<byte[]>.Failure("Không tìm thấy sổ công văn đến hoặc đã bị xóa.");
                }

                // Lấy các bản ghi DocumentTrackingBook cho công văn đến
                var query = _unitOfWork.DocumentTrackingBookRepository.GetQuery()
                    .Where(dtb => dtb.TrackingBookId == trackingBookId
                                  && !dtb.IsDeleted
                                  && dtb.Document.OrganizationId == organizationId
                                  && dtb.PublishDate >= fromDate
                                  && dtb.PublishDate <= toDate)
                    .Select(dtb => new
                    {
                        dtb.Id,
                        dtb.DocumentId,
                        dtb.SymbolNumber,
                        dtb.ValueReferenceNumber,
                        dtb.TrackingBookId,
                        dtb.PublishDate,
                        dtb.NumberPage,
                        dtb.Signer,
                        dtb.CreatedDate,
                        dtb.ModifiedDate,
                        // Lấy thông tin Document cơ bản
                        DocumentSummary = dtb.Document.Summary,
                        DocumentUrgency = dtb.Document.Urgency,
                        DocumentSecurity = dtb.Document.Security,
                        DocumentType = dtb.Document.Type,
                        DocumentStatus = dtb.Document.Status,
                        DocumentProcessingEndDate = dtb.Document.ProcessingEndDate,
                        DocumentProcessingContent = dtb.Document.ProcessingContent,
                        DocumentWorkflowId = dtb.Document.WorkflowId,
                        DocumentCreatedDate = dtb.Document.CreatedDate,
                        DocumentModifiedDate = dtb.Document.ModifiedDate,
                        // Lấy thông tin navigation
                        CategoryName = dtb.Document.Category.Name,
                        DepartmentName = dtb.Document.Department.Name,
                        OrganizationName = dtb.Document.Organization.Name,
                        CreatorFirstName = dtb.Document.User.FirstName,
                        CreatorLastName = dtb.Document.User.LastName,
                        CreatorEmail = dtb.Document.User.Email
                    })
                    .OrderBy(x => x.PublishDate);

                var entries = await query.ToListAsync();

                // Thu thập các documentId để lấy thông tin liên quan
                var documentIds = entries.Select(e => e.DocumentId).Distinct().ToList();

                // Lấy thông tin tổ chức hiện tại
                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);

                // Lấy thông tin chuyển giao mới nhất cho từng văn bản để lấy phòng ban và đơn vị nhận
                var transfers = await _unitOfWork.DocumentTransferRepository.GetQuery()
                    .Where(t => documentIds.Contains(t.DocumentId))
                    .OrderByDescending(t => t.CreatedDate)
                    .ToListAsync();

                var latestTransferByDoc = transfers
                    .GroupBy(t => t.DocumentId)
                    .ToDictionary(g => g.Key, g => g.First());

                // Tập hợp tất cả DepartmentIds cần truy vấn tên
                var allDeptIdStrings = latestTransferByDoc.Values
                    .Where(t => !string.IsNullOrWhiteSpace(t.DepartmentIds))
                    .SelectMany(t => t.DepartmentIds!.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    .Distinct()
                    .ToList();

                var deptIdInts = new List<int>();
                foreach (var s in allDeptIdStrings)
                {
                    if (int.TryParse(s, out var id)) deptIdInts.Add(id);
                }

                var departmentsDict = await _unitOfWork.DepartmentRepository.GetQuery()
                    .Where(d => deptIdInts.Contains(d.Id))
                    .ToDictionaryAsync(d => d.Id, d => d.Name);

                // Tập hợp tất cả organizationId nhận
                var receiverOrgIds = latestTransferByDoc.Values
                    .Select(t => t.OrganizationId)
                    .Distinct()
                    .ToList();

                var receiverOrgDict = await _unitOfWork.OrganizationRepository.GetQuery()
                    .Where(o => receiverOrgIds.Contains(o.Id))
                    .ToDictionaryAsync(o => o.Id, o => o.Name);

                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("SoCongVanDen");

                    // Title and filter info
                    var title = $"SỔ CÔNG VĂN ĐẾN: {trackingBook.Name}";
                    ws.Cell(1, 1).Value = title;
                    int totalTitleCols = 20;
                    ws.Range(1, 1, 1, totalTitleCols).Merge().Style
                        .Font.SetBold().Font.SetFontSize(16)
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    var filterInfo = $"Tổ chức: {organization?.Name ?? organizationId.ToString()} | Khoảng thời gian: {fromDate:dd/MM/yyyy} - {toDate:dd/MM/yyyy}";
                    ws.Cell(2, 1).Value = filterInfo;
                    ws.Range(2, 1, 2, totalTitleCols).Merge().Style
                        .Font.SetItalic()
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    int headerRow = 4;
                    int col = 1;
                    // Headers theo yêu cầu
                    int idxStt = col; ws.Cell(headerRow, col++).Value = "STT";
                    int idxSymbolNumber = col; ws.Cell(headerRow, col++).Value = "Số ký hiệu đến";
                    int idxDocumentId = col; ws.Cell(headerRow, col++).Value = "Công văn (DocumentId)";
                    int idxValueRef = col; ws.Cell(headerRow, col++).Value = "Số ký hiệu";
                    int idxSummary = col; ws.Cell(headerRow, col++).Value = "Trích yếu";
                    int idxCategory = col; ws.Cell(headerRow, col++).Value = "Thể loại";
                    int idxUrgency = col; ws.Cell(headerRow, col++).Value = "Độ khẩn";
                    int idxSecurity = col; ws.Cell(headerRow, col++).Value = "Độ mật";
                    int idxType = col; ws.Cell(headerRow, col++).Value = "Hình thức";
                    int idxPublishDate = col; ws.Cell(headerRow, col++).Value = "Ngày ban hành";
                    int idxSigner = col; ws.Cell(headerRow, col++).Value = "Người ký";
                    int idxPages = col; ws.Cell(headerRow, col++).Value = "Số trang";
                    int idxOrganization = col; ws.Cell(headerRow, col++).Value = "Đơn vị ban hành";
                    int idxCreatorName = col; ws.Cell(headerRow, col++).Value = "Người vào sổ";
                    int idxReceiverDept = col; ws.Cell(headerRow, col++).Value = "Phòng ban nhận";
                    int idxReceiverOrg = col; ws.Cell(headerRow, col++).Value = "Đơn vị nhận";

                    int totalColumns = col - 1;

                    // Header styling
                    var headerRange = ws.Range(headerRow, 1, headerRow, totalColumns);
                    headerRange.Style.Font.SetBold();
                    headerRange.Style.Fill.SetBackgroundColor(XLColor.LightGray);
                    headerRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    // Data rows
                    int dataRow = headerRow + 1;
                    int index = 1;
                    foreach (var entry in entries)
                    {
                        var creatorName = !string.IsNullOrEmpty(entry.CreatorFirstName) && !string.IsNullOrEmpty(entry.CreatorLastName)
                            ? ($"{entry.CreatorFirstName} {entry.CreatorLastName}") : string.Empty;

                        // Xác định hình thức: Nội bộ/Ngoại tuyến theo tổ chức ban hành
                        var hinhThuc = (entry.OrganizationName != null && organization != null && entry.OrganizationName == organization.Name)
                            ? "Nội bộ" : "Ngoại tuyến";

                        // Lấy thông tin nhận từ chuyển giao mới nhất
                        latestTransferByDoc.TryGetValue(entry.DocumentId, out var transfer);
                        string receiverDeptNames = string.Empty;
                        string receiverOrgName = string.Empty;
                        if (transfer != null)
                        {
                            // Tên phòng ban nhận
                            if (!string.IsNullOrWhiteSpace(transfer.DepartmentIds))
                            {
                                var names = new List<string>();
                                foreach (var s in transfer.DepartmentIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                                {
                                    if (int.TryParse(s, out var did) && departmentsDict.TryGetValue(did, out var dname))
                                    {
                                        names.Add(dname);
                                    }
                                }
                                receiverDeptNames = string.Join(", ", names);
                            }

                            // Tên đơn vị nhận
                            receiverOrgDict.TryGetValue(transfer.OrganizationId, out receiverOrgName);
                        }

                        ws.Cell(dataRow, idxStt).Value = index++;
                        ws.Cell(dataRow, idxSymbolNumber).Value = entry.SymbolNumber ?? string.Empty; // Số ký hiệu đến từ bảng documenttrackingbooks
                        ws.Cell(dataRow, idxDocumentId).Value = entry.DocumentId;
                        ws.Cell(dataRow, idxValueRef).Value = entry.ValueReferenceNumber ?? string.Empty;
                        ws.Cell(dataRow, idxSummary).Value = entry.DocumentSummary ?? string.Empty;
                        ws.Cell(dataRow, idxCategory).Value = entry.CategoryName ?? string.Empty;
                        ws.Cell(dataRow, idxUrgency).Value = entry.DocumentUrgency.ToString();
                        ws.Cell(dataRow, idxSecurity).Value = entry.DocumentSecurity.ToString();
                        ws.Cell(dataRow, idxType).Value = hinhThuc;
                        ws.Cell(dataRow, idxPublishDate).Value = entry.PublishDate?.LocalDateTime ?? DateTime.MinValue;
                        ws.Cell(dataRow, idxSigner).Value = entry.Signer ?? string.Empty;
                        ws.Cell(dataRow, idxPages).Value = entry.NumberPage;
                        ws.Cell(dataRow, idxOrganization).Value = entry.OrganizationName ?? string.Empty;
                        ws.Cell(dataRow, idxCreatorName).Value = creatorName;
                        ws.Cell(dataRow, idxReceiverDept).Value = receiverDeptNames;
                        ws.Cell(dataRow, idxReceiverOrg).Value = receiverOrgName ?? string.Empty;
                        dataRow++;
                    }

                    // Formats
                    ws.Column(idxPublishDate).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";

                    // Wrap text cho các cột dài
                    ws.Column(idxSummary).Style.Alignment.WrapText = true;
                    ws.Column(idxReceiverDept).Style.Alignment.WrapText = true;

                    // Auto filter and freeze panes
                    ws.Range(headerRow, 1, dataRow - 1, totalColumns).SetAutoFilter();
                    ws.SheetView.FreezeRows(headerRow);

                    // Borders for data
                    var dataRange = ws.Range(headerRow, 1, dataRow - 1, totalColumns);
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    ws.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        var bytes = stream.ToArray();
                        return Result<byte[]>.Success(bytes);
                    }
                }
            }
            catch (Exception ex)
            {
                return Result<byte[]>.Failure($"Có lỗi xảy ra khi xuất Excel sổ công văn đến: {ex.Message}");
            }
        }
    }
}
