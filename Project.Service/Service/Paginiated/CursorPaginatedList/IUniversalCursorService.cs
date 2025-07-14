using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.Paginiated.CursorPaginatedList
{
    public interface IUniversalCursorService
    {
        Task<UniversalCursorPaginatedList<T>> GetPagedAsync<T>(
            IQueryable<T> query,
            string cursor = null,
            int pageSize = 20,
            string sortField = "CreatedAt",
            bool ascending = true) where T : class;

        Task<UniversalCursorPaginatedList<T>> GetPagedByIdAsync<T>(
            IQueryable<T> query,
            string cursor = null,
            int pageSize = 20,
            bool ascending = true) where T : class;
    }
}
