using Project.Data.Entity;
using Project.Shared.Common;


namespace Project.Service.Service.CategoryManager
{
    public interface ICategoryService
    {
        Task<Result<List<Category>>> GetCategoriesByUserId(int userId, int pageIndex, int pageSize);
    }
}
