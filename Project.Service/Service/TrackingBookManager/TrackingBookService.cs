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

                    var newReferenceTemplate = new ReferenceTemplate
                    {
                        TrackingBookId = trackingBook.Id,
                        TemplateReferenceNumber = trackingBookAdd.ReferenceTemplate?.TemplateReferenceNumber ?? "",
                        ValueReferenceNumber = valueReferenceTemplate,
                        NumberingType = trackingBookAdd.ReferenceTemplate?.NumberingType == NumberingType.NumberingByRegister ? NumberingType.NumberingByRegister : NumberingType.NumberingByRegisterAndDocumentType,
                        CreatedDate = DateTimeOffset.UtcNow
                    };
                    _unitOfWork.ReferenceTemplateRepository.Add(newReferenceTemplate);
                    await _unitOfWork.SaveChangesAsync();
                    trackingBookView.TemplateReference = newReferenceTemplate.ValueReferenceNumber;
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
                        var rf = await _unitOfWork.ReferenceTemplateRepository.GetQuery()
                            .Where(rt => rt.TrackingBookId == trackingBook.Id)
                            .FirstOrDefaultAsync();

                        trackingBookView.TemplateReference = rf?.ValueReferenceNumber;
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
                    var rf = await _unitOfWork.ReferenceTemplateRepository.GetQuery()
                        .Where(rt => rt.TrackingBookId == trackingBook.Id)
                        .FirstOrDefaultAsync();

                    trackingBookView.TemplateReference = rf?.ValueReferenceNumber;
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
                var document =  await _unitOfWork.DocumentRepository.GetByIdAsync(documentID);
                if (document == null)
                {
                    return Result<bool>.Failure("Không tìm thấy tài liệu.");
                }
                document.TrackingBookId = trackingBookId;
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
    }
}
