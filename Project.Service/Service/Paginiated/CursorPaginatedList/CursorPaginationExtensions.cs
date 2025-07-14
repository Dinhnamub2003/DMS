using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.Paginiated.CursorPaginatedList
{
    public static class CursorPaginationExtensions
    {
        private static readonly IUniversalCursorService _cursorService = new UniversalCursorService();

        // 🎯 Extension method cho IQueryable
        public static async Task<UniversalCursorPaginatedList<T>> ToCursorPagedListAsync<T>(
            this IQueryable<T> query,
            string cursor = null,
            int pageSize = 20,
            string sortBy = "CreatedAt",
            bool ascending = true) where T : class
        {
            return await _cursorService.GetPagedAsync(query, cursor, pageSize, sortBy, ascending);
        }

        // 🎯 Shorthand cho Id pagination
        public static async Task<UniversalCursorPaginatedList<T>> ToCursorPagedByIdAsync<T>(
            this IQueryable<T> query,
            string cursor = null,
            int pageSize = 20,
            bool ascending = true) where T : class
        {
            return await _cursorService.GetPagedByIdAsync(query, cursor, pageSize, ascending);
        }

        // 🎯 Fluent configuration
        public static CursorQueryBuilder<T> UseCursorPagination<T>(this IQueryable<T> query) where T : class
        {
            return new CursorQueryBuilder<T>(query);
        }
    }

    // 🔧 Fluent builder
    public class CursorQueryBuilder<T> where T : class
    {
        private readonly IQueryable<T> _query;
        private string _cursor;
        private int _pageSize = 20;
        private string _sortBy = "CreatedAt";
        private bool _ascending = true;

        public CursorQueryBuilder(IQueryable<T> query)
        {
            _query = query;
        }

        public CursorQueryBuilder<T> WithCursor(string cursor)
        {
            _cursor = cursor;
            return this;
        }

        public CursorQueryBuilder<T> WithPageSize(int pageSize)
        {
            _pageSize = pageSize;
            return this;
        }

        public CursorQueryBuilder<T> SortBy(string field, bool ascending = true)
        {
            _sortBy = field;
            _ascending = ascending;
            return this;
        }

        public CursorQueryBuilder<T> SortById(bool ascending = true)
        {
            return SortBy("Id", ascending);
        }

        public CursorQueryBuilder<T> SortByCreatedAt(bool ascending = true)
        {
            return SortBy("CreatedAt", ascending);
        }

        public async Task<UniversalCursorPaginatedList<T>> ExecuteAsync()
        {
            var service = new UniversalCursorService();
            return await service.GetPagedAsync(_query, _cursor, _pageSize, _sortBy, _ascending);
        }
    }
}
