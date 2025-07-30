using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Project.Data.Data;
using Project.Data.Entity;
using Project.Data.Enum;


namespace Project.Business.Infrastructure.EmailRepository
{
    public class EmailRequestQueueRepository : BaseRepository<EmailRequestQueue, ApplicationDbContext>, IEmailRequestQueueRepository
    {
        public EmailRequestQueueRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<EmailRequestQueue>> GetEmailRequestQueueToSend(int upperLimitNumberRetry)
        {
            return await dbset
                .Where(erq => erq.Status == EmailRequestStatus.PENDING ||
                              (erq.Retry && erq.Status == EmailRequestStatus.SENT_FAIL && erq.NumberOfTimeRetried < upperLimitNumberRetry))
                .ToListAsync();
        }

        public async Task UpdateSendSuccessEmails(List<int> ids)
        {
            await dbset.Where(erq => ids.Contains(erq.Id))
                       .ExecuteUpdateAsync(s => s.SetProperty(erq => erq.Status, EmailRequestStatus.SENT_SUCCESS)
                                                 .SetProperty(erq => erq.SentTime, DateTime.Now)); // Add SentTime update
        }

        public async Task UpdateSendFailedEmails(List<int> ids)
        {
            await dbset.Where(erq => ids.Contains(erq.Id))
                       .ExecuteUpdateAsync(s => s.SetProperty(erq => erq.Status, EmailRequestStatus.SENT_FAIL)
                                                 .SetProperty(erq => erq.NumberOfTimeRetried, erq => erq.NumberOfTimeRetried + 1));
        }
    }
}
