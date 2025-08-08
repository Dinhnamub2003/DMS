using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Model.Model.EmailModel;

namespace Project.Service.Service.Email
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string toEmail, string subject, string body, List<AttachmentInfo> attachments = null);
    }
}
