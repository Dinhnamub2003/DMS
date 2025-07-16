using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Shared.Common;


namespace Project.Service.Service.CategoryManager
{
    public class CategoryService(IUnitOfWork unitOfWork) : ICategoryService
    {


        public async Task<Result<List<Category>>> GetCategoriesByUserId(int userId)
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
                    return Result<List<Category>>.Failure("Không tìm thấy hình thức công văn.");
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
