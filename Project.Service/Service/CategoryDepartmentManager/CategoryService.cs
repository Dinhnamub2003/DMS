using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;


namespace Project.Service.Service.CategoryManager
{
    public class CategoryService(IUnitOfWork unitOfWork) : ICategoryService
    {
        public async Task<Result<List<Category>>> GetAllCategoriesByOrganizationAsync(int organizationId)
        {
            try
            {
                var categories = await unitOfWork.CategoryRepository.GetQuery()
                    .Where(c => c.Department.OrganizationId == organizationId)
                    .ToListAsync();
                if (categories == null || !categories.Any())
                {
                    return Result<List<Category>>.Failure("No categories found for this organization.");
                }
                return Result<List<Category>>.Success(categories);
            }
            catch (Exception ex)
            {
                return Result<List<Category>>.Failure($"Error fetching categories: {ex.Message}");
            }
        }

        public async Task<Result<List<Category>>> GetCategoriesByListId(List<int> categoryId, int userId)
        {
            try
            {
                if (categoryId == null || !categoryId.Any())
                    return Result<List<Category>>.Failure("Danh sách CategoryId rỗng.");

                // Lấy DeptId của user
                var deptId = await unitOfWork.AppUserRepository
                    .GetQuery()
                    .Where(u => u.Id == userId && !u.IsDeleted)
                    .Select(u => u.DeptId)
                    .FirstOrDefaultAsync();

                if (deptId == 0)
                    return Result<List<Category>>.Failure("Không tìm thấy phòng ban của người dùng.");

                // Lấy category theo list Id và DeptId
                var categories = await unitOfWork.CategoryRepository
                    .GetQuery()
                    .Where(c => categoryId.Contains(c.Id) && c.DeptId == deptId && !c.IsDeleted)
                    .ToListAsync();

                if (!categories.Any())
                    return Result<List<Category>>.Failure("Không tìm thấy danh mục nào phù hợp.");

                return Result<List<Category>>.Success(categories);
            }
            catch (Exception ex)
            {
                return Result<List<Category>>.Failure($"Error when fetching category: {ex.Message}");
            }
        }
            
            


        public async Task<Result<List<Category>>> GetCategoriesByUserId(int userId, string? keyword = null)
        {
            try
            {
                var categories = await unitOfWork.AppUserRepository
                   .GetQuery()
                   .Where(u => u.Id == userId)
                   .SelectMany(u => u.Department.Categories)
                   .ToListAsync();


                if (categories == null || !categories.Any())
                {
                    return Result<List<Category>>.Failure("Không tìm thấy danh mục nào.");
                }

                // Nếu có từ khóa tìm kiếm thì lọc lại danh sách
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    categories = [.. categories.Where(c => c.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))];
                }

                if (!categories.Any())
                {
                    return Result<List<Category>>.Failure("Không tìm thấy danh mục nào phù hợp với từ khóa.");
                }

                return Result<List<Category>>.Success(categories);
            }
            catch (Exception ex)
            {
                return Result<List<Category>>.Failure(ex.Message);
            }
        }

    }
}
