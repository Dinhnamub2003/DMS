using Project.Data.Data;
using Project.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Business.Infrastructure.Repository
{
    public class SignDocumentRepository : BaseRepository<SignDocument, ApplicationDbContext>
    {
        public SignDocumentRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
