using Project.Data.Data;
using Project.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Business.Infrastructure.Repository
{
    public class DocumentShareRepository : BaseRepository<DocumentShared, ApplicationDbContext>
    {
        public DocumentShareRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
