using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Project.Data.Data;
using Project.Data.Entity;

namespace Project.Business.Infrastructure.EmailRepository
{
    public class EmailTemplateRepository : BaseRepository<EmailTemplate, ApplicationDbContext>, IEmailTemplateRepository
    {
        public EmailTemplateRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<EmailTemplate> GetEmailTemplateById(int id)
        {
            return await dbset.FirstOrDefaultAsync(et => et.Id == id);
        }

        public async Task<EmailTemplate> GetEmailTemplateByKeyword(string keyword)
        {
            return await dbset.FirstOrDefaultAsync(et => et.Keyword.Contains(keyword));
        }

        public async Task<EmailTemplate> CheckDuplicatedKeyword(int id, string keyword)
        {
            return await dbset.FirstOrDefaultAsync(et => et.Keyword == keyword && et.Id != id);
        }
    }
}
