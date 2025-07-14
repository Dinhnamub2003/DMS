using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Data;
using Project.Data.Entity;

namespace Project.Business.Infrastructure.Repository
{
    public class DocumentProcessRepository : BaseRepository<DocumentProcess, ApplicationDbContext>
    {
        public DocumentProcessRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
