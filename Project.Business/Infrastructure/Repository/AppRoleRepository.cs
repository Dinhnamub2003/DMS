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
   

    public class AppRoleRepository : BaseRepository<AppRole, ApplicationDbContext>
    {
        public AppRoleRepository(ApplicationDbContext context) : base(context)
        {
        }

    }

}
