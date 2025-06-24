using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Project.Service.Service.Paginiated.CursorPaginatedList
{
    public class UniversalCursorService : IUniversalCursorService
    {
        // 🎯 Phương thức chính - tự động detect kiểu dữ liệu
        public async Task<UniversalCursorPaginatedList<T>> GetPagedAsync<T>(
            IQueryable<T> query,
            string cursor = null,
            int pageSize = 20,
            string sortField = "CreatedAt",
            bool ascending = true) where T : class
        {
            var entityType = typeof(T);
            var property = entityType.GetProperty(sortField);

            if (property == null)
                throw new ArgumentException($"Property '{sortField}' not found in {entityType.Name}");

            var propertyType = property.PropertyType;

            // 🔍 Auto-detect cursor type
            var cursorType = GetCursorType(propertyType);
            var cursorInfo = new CursorInfo
            {
                Value = cursor,
                Type = cursorType,
                Ascending = ascending,
                SortField = sortField
            };

            return await ProcessCursorPagination(query, cursorInfo, pageSize);
        }

        // 🎯 Phương thức đặc biệt cho Id
        public async Task<UniversalCursorPaginatedList<T>> GetPagedByIdAsync<T>(
            IQueryable<T> query,
            string cursor = null,
            int pageSize = 20,
            bool ascending = true) where T : class
        {
            return await GetPagedAsync<T>(query, cursor, pageSize, "Id", ascending);
        }

        // 🔧 Core processing method
        private async Task<UniversalCursorPaginatedList<T>> ProcessCursorPagination<T>(
            IQueryable<T> query,
            CursorInfo cursorInfo,
            int pageSize) where T : class
        {
            // 📝 Apply cursor filter
            if (!string.IsNullOrEmpty(cursorInfo.Value))
            {
                query = ApplyCursorFilter(query, cursorInfo);
            }

            // 📝 Apply sorting
            query = ApplySorting(query, cursorInfo);

            // 📝 Fetch data
            var items = await query.Take(pageSize + 1).ToListAsync();

            var hasNext = items.Count > pageSize;
            if (hasNext)
                items.RemoveAt(items.Count - 1);

            // 📝 Generate next cursor
            var nextCursor = hasNext && items.Any() ?
                GenerateNextCursor(items.Last(), cursorInfo) : null;

            return new UniversalCursorPaginatedList<T>(
                items, hasNext, !string.IsNullOrEmpty(cursorInfo.Value),
                nextCursor, cursorInfo.Value, pageSize, cursorInfo);
        }

        // 🔍 Detect cursor type from property type
        private CursorType GetCursorType(Type propertyType)
        {
            if (propertyType == typeof(int) || propertyType == typeof(int?) ||
                propertyType == typeof(long) || propertyType == typeof(long?))
                return CursorType.Integer;

            if (propertyType == typeof(Guid) || propertyType == typeof(Guid?))
                return CursorType.Guid;

            if (propertyType == typeof(DateTime) || propertyType == typeof(DateTime?))
                return CursorType.DateTime;

            if (propertyType == typeof(string))
                return CursorType.String;

            throw new NotSupportedException($"Property type {propertyType.Name} is not supported for cursor pagination");
        }

        // 🔧 Apply cursor filter based on type
        private IQueryable<T> ApplyCursorFilter<T>(IQueryable<T> query, CursorInfo cursorInfo) where T : class
        {
            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, cursorInfo.SortField);

            Expression comparison = null;

            switch (cursorInfo.Type)
            {
                case CursorType.Integer:
                    var intValue = int.Parse(cursorInfo.Value);
                    var intConstant = Expression.Constant(intValue);
                    comparison = cursorInfo.Ascending ?
                        Expression.GreaterThan(property, intConstant) :
                        Expression.LessThan(property, intConstant);
                    break;

                case CursorType.Guid:
                    var guidValue = Guid.Parse(cursorInfo.Value);
                    var guidConstant = Expression.Constant(guidValue);
                    // Guid comparison by string representation
                    var guidToString = Expression.Call(property, "ToString", null);
                    var guidStringConstant = Expression.Constant(guidValue.ToString());
                    comparison = cursorInfo.Ascending ?
                        Expression.GreaterThan(guidToString, guidStringConstant) :
                        Expression.LessThan(guidToString, guidStringConstant);
                    break;

                case CursorType.DateTime:
                    var dateValue = DateTime.Parse(cursorInfo.Value);
                    var dateConstant = Expression.Constant(dateValue);
                    comparison = cursorInfo.Ascending ?
                        Expression.GreaterThan(property, dateConstant) :
                        Expression.LessThan(property, dateConstant);
                    break;

                case CursorType.String:
                    var stringConstant = Expression.Constant(cursorInfo.Value);
                    comparison = cursorInfo.Ascending ?
                        Expression.GreaterThan(property, stringConstant) :
                        Expression.LessThan(property, stringConstant);
                    break;
            }

            if (comparison != null)
            {
                var lambda = Expression.Lambda<Func<T, bool>>(comparison, parameter);
                query = query.Where(lambda);
            }

            return query;
        }

        // 🔧 Apply sorting
        private IQueryable<T> ApplySorting<T>(IQueryable<T> query, CursorInfo cursorInfo) where T : class
        {
            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, cursorInfo.SortField);
            var lambda = Expression.Lambda(property, parameter);

            var methodName = cursorInfo.Ascending ? "OrderBy" : "OrderByDescending";
            var resultExpression = Expression.Call(
                typeof(Queryable),
                methodName,
                new Type[] { typeof(T), property.Type },
                query.Expression,
                Expression.Quote(lambda));

            return query.Provider.CreateQuery<T>(resultExpression);
        }

        // 🔧 Generate next cursor
        private string GenerateNextCursor<T>(T item, CursorInfo cursorInfo) where T : class
        {
            var property = typeof(T).GetProperty(cursorInfo.SortField);
            var value = property.GetValue(item);

            return value?.ToString();
        }
    }
}
