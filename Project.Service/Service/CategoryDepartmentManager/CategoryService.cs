using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;


namespace Project.Service.Service.CategoryManager
{
    public class CategoryService(IUnitOfWork unitOfWork, IMapper mapper) : ICategoryService
    {


        public async Task<Result<List<Category>>> GetCategoriesByUserId(int userId,int pageIndex, int pageSize)
        {
            try
            {
                var categories = await unitOfWork.CategoryRepository
                    .GetQuery()
                    .Where(u => u.Id == userId)
                    .SelectMany(u => u.Department.Categories)
                    .ToListAsync();
                var pageEntities = await PaginatedList<Category>.CreateAsync(
                      categories.AsQueryable(),
                      pageIndex,
                      pageSize
                  );
                // Chuyển đổi sang ViewModel
                if (pageEntities == null || !pageEntities.Any())
                {
                    return Result<List<Category>>.Failure("Không tìm thấy hình thức công văn");
                }
                var pageViewModels = new PaginatedList<Category>(
                      mapper.Map<List<Category>>(pageEntities),
                      pageEntities.TotalPages,
                      pageEntities.PageIndex,
                      pageSize
                  );
                return Result<List<Category>>.Success(pageViewModels);
            }
            catch (Exception ex)
            {
                return Result<List<Category>>.Failure(ex.Message);
            }
        }
    }
}
