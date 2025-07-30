using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Entity;

namespace Project.Business.Infrastructure.EmailRepository
{
    public interface IEmailRequestQueueRepository : IBaseRepository<EmailRequestQueue>
    {
        Task<List<EmailRequestQueue>> GetEmailRequestQueueToSend(int upperLimitNumberRetry);
        Task UpdateSendSuccessEmails(List<int> ids);
        Task UpdateSendFailedEmails(List<int> ids);
    }
}
