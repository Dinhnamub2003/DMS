using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Data;
using Project.Data.Entity;

namespace Project.Business.Infrastructure.Repository
{



    public class OrganizationInvitationRepository : BaseRepository<OrganizationInvitation, ApplicationDbContext>
    {
        public OrganizationInvitationRepository(ApplicationDbContext context) : base(context)
        {
        }

    }

}
