// File: D:\SE1745\Project.DMS\Project.Service\Service\Email\EmailSender.cs

using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Options; // THÊM DÒNG NÀY
using Project.Model.Model.EmailModel; // Đảm bảo namespace này đúng

namespace Project.Service.Service.Email
{
    public class EmailSender : IEmailSender
    {
        private readonly SmtpSettings _smtpSettings; // Giả định bạn có một lớp cấu hình SMTP

        // SỬA ĐỔI CONSTRUCTOR TẠI ĐÂY
        public EmailSender(IOptions<SmtpSettings> smtpSettingsOptions) // Constructor để inject cấu hình SMTP
        {
            _smtpSettings = smtpSettingsOptions.Value; // Lấy đối tượng SmtpSettings từ IOptions
        }

        public async Task SendEmailAsync(string email, string subject, string message, List<AttachmentInfo> attachments)
        {
            // Sử dụng 'using' cho MailMessage để đảm bảo nó và các tệp đính kèm được giải phóng đúng cách
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(_smtpSettings.SenderEmail, _smtpSettings.SenderName);
                mail.To.Add(email);
                mail.Subject = subject;
                mail.Body = message;
                mail.IsBodyHtml = true; // Nếu nội dung email là HTML

                if (attachments != null && attachments.Count > 0)
                {
                    foreach (var attachInfo in attachments)
                    {
                        if (!string.IsNullOrEmpty(attachInfo.Content))
                        {
                            try
                            {
                                byte[] fileBytes = Convert.FromBase64String(attachInfo.Content);
                                // KHÔNG sử dụng 'using' ở đây cho MemoryStream!
                                // Đối tượng Attachment sẽ quản lý việc giải phóng MemoryStream này.
                                MemoryStream stream = new MemoryStream(fileBytes);

                                // Dòng 86 (hoặc tương đương) sẽ là dòng này:
                                mail.Attachments.Add(new Attachment(stream, attachInfo.FileName, attachInfo.ContentType));
                            }
                            catch (FormatException ex)
                            {
                                // Xử lý lỗi nếu chuỗi Base64 không hợp lệ
                                Console.WriteLine($"Lỗi giải mã Base64 cho tệp {attachInfo.FileName}: {ex.Message}");
                                // Bạn có thể chọn bỏ qua tệp này hoặc ném lại ngoại lệ
                            }
                            catch (Exception ex)
                            {
                                // Xử lý các lỗi khác khi tạo attachment
                                Console.WriteLine($"Lỗi khi thêm tệp đính kèm {attachInfo.FileName}: {ex.Message}");
                            }
                        }
                    }
                }

                // Sử dụng 'using' cho SmtpClient để đảm bảo nó được giải phóng đúng cách
                using (SmtpClient smtp = new SmtpClient(_smtpSettings.SmtpHost, _smtpSettings.SmtpPort))
                {
                    smtp.EnableSsl = _smtpSettings.EnableSsl;
                    smtp.Credentials = new System.Net.NetworkCredential(_smtpSettings.SmtpUsername, _smtpSettings.SmtpPassword);
                    // Cấu hình thêm các thuộc tính khác của SmtpClient nếu cần, ví dụ: DeliveryMethod, UseDefaultCredentials

                    await smtp.SendMailAsync(mail);
                }
            } // MailMessage và các Attachments của nó sẽ được giải phóng ở đây
        }
    }

    // Lớp SmtpSettings (ví dụ, bạn cần định nghĩa nó trong dự án của mình)
    public class SmtpSettings
    {
        public string SenderEmail { get; set; }
        public string SenderName { get; set; }
        public string SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public string SmtpUsername { get; set; }
        public string SmtpPassword { get; set; }
        public bool EnableSsl { get; set; }
    }
}
