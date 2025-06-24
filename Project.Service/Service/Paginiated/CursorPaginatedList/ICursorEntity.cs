using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.Paginiated.CursorPaginatedList
{
    public interface ICursorEntity
    {
        object GetId();           // Lấy ID của record
        DateTime GetCreatedAt();  // Lấy thời gian tạo
    }

}
