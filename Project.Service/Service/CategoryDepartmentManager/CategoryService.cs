using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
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


        public async Task<Result<List<Category>>> GetCategoriesByUserId(int userId, string? keyword = null)
        {
            try
            {
                var categories = await unitOfWork.CategoryRepository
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
                    categories = categories
                        .Where(c => c.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                        .ToList();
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
