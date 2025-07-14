using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.Paginiated.CursorPaginatedList
{
    public class UniversalCursorPaginatedList<T> : List<T> where T : class
    {
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }
        public string NextCursor { get; set; }
        public string PreviousCursor { get; set; }
        public int PageSize { get; set; }
        public CursorInfo CursorInfo { get; set; }

        public UniversalCursorPaginatedList(List<T> items, bool hasNext, bool hasPrevious,
            string nextCursor, string previousCursor, int pageSize, CursorInfo cursorInfo)
        {
            HasNextPage = hasNext;
            HasPreviousPage = hasPrevious;
            NextCursor = nextCursor;
            PreviousCursor = previousCursor;
            PageSize = pageSize;
            CursorInfo = cursorInfo;
            AddRange(items);
        }
    }
}
