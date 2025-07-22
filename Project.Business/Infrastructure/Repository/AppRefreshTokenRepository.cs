using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Data;
using Project.Data.Entity;

namespace Project.Business.Infrastructure.Repository
{
   

    public class AppRefreshTokenRepository : BaseRepository<AppRefreshToken, ApplicationDbContext>
    {
        public AppRefreshTokenRepository(ApplicationDbContext context) : base(context)
        {
        }

    }



}
