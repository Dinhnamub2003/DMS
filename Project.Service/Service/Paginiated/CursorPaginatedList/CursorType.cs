using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.Paginiated.CursorPaginatedList
{
    public enum CursorType
    {
        Integer,    // int, long (1, 2, 3...)
        Guid,       // Guid (123e4567-e89b-12d3...)
        DateTime,   // DateTime (2024-01-01T10:00:00)
        String,     // string ("abc", "def"...)
        Composite   // Kết hợp nhiều field
    }

}
