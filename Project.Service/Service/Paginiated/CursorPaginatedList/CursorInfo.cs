using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.Paginiated.CursorPaginatedList
{
    public class CursorInfo
    {
        public string Value { get; set; }      // Giá trị cursor (ví dụ: "123", "2024-01-01")
        public CursorType Type { get; set; }   // Loại cursor (int, Guid, DateTime...)
        public bool Ascending { get; set; }    // Sắp xếp tăng dần hay giảm dần
        public string SortField { get; set; }  // Field để sắp xếp ("Id", "CreatedAt"...)
    }

}
