using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Entity;

namespace Project.Business.Infrastructure.EmailRepository
{
    public interface IEmailTemplateRepository : IBaseRepository<EmailTemplate>
    {
        Task<EmailTemplate> GetEmailTemplateById(int id);
        Task<EmailTemplate> GetEmailTemplateByKeyword(string keyword);
        Task<EmailTemplate> CheckDuplicatedKeyword(int id, string keyword);
    }
}
