using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Entity;
using Project.Model.Model.OrganizationModel.OrganizationInvitationModel; // Import ResponseModel

namespace Project.Service.Service.Email.QueueService
{
    public interface IEmailQueueService
    {
        Task<ResponseModel> ProcessPendingEmailsAsync(); // Changed to return ResponseModel
        Task<ResponseModel<int>> GetPendingEmailCountAsync(); // Changed to return ResponseModel<int>
        Task<ResponseModel<bool>> RetryFailedEmailAsync(int emailId); // Changed to return ResponseModel<bool>
        Task<ResponseModel<List<EmailRequestQueue>>> GetEmailHistoryAsync(int pageNumber, int pageSize); // Changed to return ResponseModel<List<EmailRequestQueue>>
    }
}
