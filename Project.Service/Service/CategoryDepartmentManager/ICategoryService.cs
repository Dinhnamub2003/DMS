using Project.Data.Entity;
using Project.Shared.Common;


namespace Project.Service.Service.CategoryManager
{
    public interface ICategoryService
    {
        Task<Result<List<Category>>> GetCategoriesByUserId(int userId, string? keyword = null);
        Task<Result<List<Category>>> GetCategoriesByListId(List<int> categoryId, int userId);
        Task<Result<List<Category>>> GetAllCategoriesByOrganizationAsync(int organizationId);
    }
}
